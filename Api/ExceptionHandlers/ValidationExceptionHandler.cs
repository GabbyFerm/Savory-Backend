using Api.ErrorResponses;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;

namespace Api.ExceptionHandlers;

/// <summary>
/// Answers with 400 and a list of messages per field when a request breaks a validation rule
/// </summary>
public class ValidationExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ValidationExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
        {
            // Not a validation error, so let the next handler take it
            return false;
        }

        // Field names are written like in the JSON body, for example "newPassword"
        var failuresByField = validationException.Errors
            .GroupBy(failure => JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName))
            .ToList();

        var messagesByField = failuresByField.ToDictionary(
            field => field.Key,
            field => field.Select(failure => failure.ErrorMessage).ToArray());

        // The same errors in the same order, but as codes that the frontend can translate
        var codesByField = failuresByField.ToDictionary(
            field => field.Key,
            field => field.Select(failure => failure.ToExtensions()).ToArray());

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new HttpValidationProblemDetails(messagesByField)
            {
                Status = StatusCodes.Status400BadRequest,
                Extensions = { ["errorCodes"] = codesByField }
            }
        });
    }
}
