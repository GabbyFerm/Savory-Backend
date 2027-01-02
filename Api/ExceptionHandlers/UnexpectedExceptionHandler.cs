using Api.ErrorResponses;
using Application.Common.Errors;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.ExceptionHandlers;

/// <summary>
/// Answers with 500 when something unexpected goes wrong.
/// The details are only written to the log, because they can reveal how the system works
/// </summary>
public class UnexpectedExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<UnexpectedExceptionHandler> _logger;

    public UnexpectedExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<UnexpectedExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unexpected error in {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Detail = GeneralErrors.Unexpected.Message,
                Extensions = GeneralErrors.Unexpected.ToExtensions()
            }
        });
    }
}
