using Application.Common.Models;

namespace Application.Common.Errors;

/// <summary>
/// Errors that can happen anywhere in the API
/// </summary>
public static class GeneralErrors
{
    public static readonly AppError Unexpected =
        new("general.unexpected", "Something went wrong on our side. Please try again later.");

    public static readonly AppError TooManyRequests =
        new("general.tooManyRequests", "Too many requests. Please wait a while and try again.", ErrorType.TooManyRequests);

    public static readonly AppError PageNumberTooLow = new("general.pageNumberTooLow", "Page number must be at least 1");

    public static readonly AppError PageSizeTooLow = new("general.pageSizeTooLow", "Page size must be at least 1");

    public static readonly AppError PageSizeTooHigh = new("general.pageSizeTooHigh", "Page size cannot exceed 100");
}
