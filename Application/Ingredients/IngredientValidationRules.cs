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
            .NotEmpty().WithMessage("Ingredient name is required")
            .MaximumLength(100).WithMessage("Ingredient name must not exceed 100 characters");
    }
}
