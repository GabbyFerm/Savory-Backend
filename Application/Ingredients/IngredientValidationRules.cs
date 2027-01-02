using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Ingredients;

/// <summary>
/// Validation rules that several ingredient commands share
/// </summary>
public static class IngredientValidationRules
{
    /// <summary>
    /// The name is required and must fit in the list
    /// </summary>
    public static IRuleBuilderOptions<T, string> MustBeIngredientName<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithError(IngredientErrors.NameMissing)
            .MaximumLength(100).WithError(IngredientErrors.NameTooLong);
    }
}
