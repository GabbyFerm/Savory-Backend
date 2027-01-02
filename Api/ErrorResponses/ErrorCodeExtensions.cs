using Application.Common.Models;
using FluentValidation.Results;

namespace Api.ErrorResponses;

/// <summary>
/// The fields that we add to ProblemDetails, so that the frontend can show errors in the user's language
/// </summary>
public static class ErrorCodeExtensions
{
    /// <summary>
    /// For one error: its code, and the values that belong in the message
    /// </summary>
    public static Dictionary<string, object?> ToExtensions(this AppError error)
    {
        var extensions = new Dictionary<string, object?> { ["code"] = error.Code };

        if (error.Values != null)
        {
            extensions["values"] = error.Values;
        }

        return extensions;
    }

    /// <summary>
    /// For one broken validation rule: the same fields as above
    /// </summary>
    public static Dictionary<string, object?> ToExtensions(this ValidationFailure failure)
    {
        // WithError saves the whole error as the state of the rule
        return failure.CustomState is AppError error
            ? error.ToExtensions()
            : new Dictionary<string, object?> { ["code"] = failure.ErrorCode };
    }
}
