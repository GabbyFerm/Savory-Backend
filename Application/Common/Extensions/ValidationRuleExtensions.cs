using Application.Common.Models;
using FluentValidation;

namespace Application.Common.Extensions;

public static class ValidationRuleExtensions
{
    /// <summary>
    /// Used instead of WithMessage. The whole error follows along, so the API can send its code too
    /// </summary>
    public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule, AppError error)
    {
        return rule
            .WithMessage(error.Message)
            .WithErrorCode(error.Code)
            .WithState(_ => error);
    }
}
