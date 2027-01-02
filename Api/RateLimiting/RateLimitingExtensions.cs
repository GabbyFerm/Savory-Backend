using Api.ErrorResponses;
using Application.Common.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using System.Threading.RateLimiting;

namespace Api.RateLimiting;

public static class RateLimitingExtensions
{
    /// <summary>
    /// Limits how many requests one visitor can send, so bots can't create lots of accounts or guess passwords
    /// </summary>
    public static IServiceCollection AddRateLimitConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration.GetSection(RateLimitSettings.SectionName).Get<RateLimitSettings>()
            ?? new RateLimitSettings();

        services.AddRateLimiter(options =>
        {
            // Counts every request
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                LimitPerVisitor(httpContext, settings.RequestsPerMinute, TimeSpan.FromMinutes(1)));

            // Stricter limits, only for the endpoints that ask for them
            options.AddPolicy(RateLimitPolicies.PasswordAttempts, httpContext =>
                LimitPerVisitor(httpContext, settings.PasswordAttemptsPerMinute, TimeSpan.FromMinutes(1)));
            options.AddPolicy(RateLimitPolicies.Registration, httpContext =>
                LimitPerVisitor(httpContext, settings.RegistrationsPerHour, TimeSpan.FromHours(1)));

            options.OnRejected = WriteTooManyRequestsAsync;
        });

        return services;
    }

    /// <summary>
    /// Every IP address gets its own counter, which starts over when the time window has passed
    /// </summary>
    private static RateLimitPartition<string> LimitPerVisitor(HttpContext httpContext, int maxRequests, TimeSpan window)
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = maxRequests,
            Window = window
        });
    }

    /// <summary>
    /// Answers with 429 in the same error format as the rest of the API
    /// </summary>
    private static async ValueTask WriteTooManyRequestsAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var httpContext = context.HttpContext;
        httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

        // Tells the client how many seconds to wait
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var waitTime))
        {
            httpContext.Response.Headers.RetryAfter =
                Math.Ceiling(waitTime.TotalSeconds).ToString(CultureInfo.InvariantCulture);
        }

        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status429TooManyRequests,
                Detail = GeneralErrors.TooManyRequests.Message,
                Extensions = GeneralErrors.TooManyRequests.ToExtensions()
            }
        });
    }
}
