using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks that one visitor can't send too many requests. Every test starts its own API with low limits
/// </summary>
public class RateLimitTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string FirstVisitor = "203.0.113.1";
    private const string SecondVisitor = "203.0.113.2";
    private readonly CustomWebApplicationFactory _factory;

    public RateLimitTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_OverTheLimit_ShouldReturn429WithRetryAfter()
    {
        var client = CreateClientWithLimit("PasswordAttemptsPerMinute", 2);
        await TryLoginAsync(client, FirstVisitor);
        await TryLoginAsync(client, FirstVisitor);

        var response = await TryLoginAsync(client, FirstVisitor);

        response.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        response.Headers.RetryAfter!.Delta.Should().BePositive();
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Status.Should().Be(429);
        problem.Detail.Should().StartWith("Too many requests");
    }

    [Fact]
    public async Task Login_OverTheLimit_ShouldNotStopOtherVisitors()
    {
        var client = CreateClientWithLimit("PasswordAttemptsPerMinute", 1);
        await TryLoginAsync(client, FirstVisitor);

        (await TryLoginAsync(client, FirstVisitor)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        (await TryLoginAsync(client, SecondVisitor)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_OverTheLimit_ShouldReturn429()
    {
        var client = CreateClientWithLimit("RegistrationsPerHour", 1);
        await TryRegisterAsync(client);

        (await TryRegisterAsync(client)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task AnyEndpoint_OverTheLimit_ShouldReturn429_ButHealthShouldWork()
    {
        var client = CreateClientWithLimit("RequestsPerMinute", 1);
        await client.GetAsync("/api/v1/recipes");

        (await client.GetAsync("/api/v1/recipes")).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        (await client.GetAsync("/health")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private HttpClient CreateClientWithLimit(string settingName, int limit) =>
        _factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting($"RateLimiting:{settingName}", limit.ToString());
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, FakeIpAddressFilter>());
        }).CreateClient();

    private static Task<HttpResponseMessage> TryLoginAsync(HttpClient client, string ipAddress)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/login")
        {
            Content = JsonContent.Create(new { email = "nobody@example.com", password = "Test123" })
        };
        request.Headers.Add(FakeIpAddressFilter.HeaderName, ipAddress);

        return client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> TryRegisterAsync(HttpClient client) =>
        client.PostAsJsonAsync("/api/v1/auth/register", new { });

    /// <summary>
    /// The test server has no IP addresses, so the tests choose one with a header
    /// </summary>
    private class FakeIpAddressFilter : IStartupFilter
    {
        public const string HeaderName = "Test-Ip-Address";

        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((httpContext, nextStep) =>
            {
                if (IPAddress.TryParse(httpContext.Request.Headers[HeaderName], out var ipAddress))
                {
                    httpContext.Connection.RemoteIpAddress = ipAddress;
                }

                return nextStep(httpContext);
            });
            next(app);
        };
    }
}
