using Api.ErrorResponses;
using Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Shared by all controllers, so that every failed operation gets the same error format
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// Turns a failed operation into ProblemDetails with the matching status code
    /// </summary>
    protected ObjectResult ToProblem(AppError error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
            _ => StatusCodes.Status400BadRequest
        };

        return Problem(detail: error.Message, statusCode: statusCode, extensions: error.ToExtensions());
    }
}
