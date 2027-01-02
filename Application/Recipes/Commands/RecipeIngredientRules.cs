using Application.Common.Errors;
using Application.Common.Extensions;
using Application.DTOs;
using FluentValidation;

namespace Application.Recipes.Commands;

/// <summary>
/// Ingredient rules shared by the create and update validators
/// </summary>
public static class RecipeIngredientRules
{
    /// <summary>
    /// Each ingredient can only be used once per recipe, because recipe and ingredient
    /// together are the primary key in the RecipeIngredients table
    /// </summary>
    public static IRuleBuilderOptions<T, List<RecipeIngredientCreateDto>> MustNotRepeatIngredients<T>(
        this IRuleBuilder<T, List<RecipeIngredientCreateDto>> ruleBuilder)
    {
        return ruleBuilder
            .Must(HaveUniqueIngredients)
            .WithError(RecipeErrors.IngredientRepeated);
    }

    private static bool HaveUniqueIngredients(List<RecipeIngredientCreateDto>? ingredients)
    {
        // A missing list is handled by the NotEmpty rule
        if (ingredients == null)
        {
            return true;
        }

        var uniqueCount = ingredients.Select(i => i.IngredientId).Distinct().Count();
        return uniqueCount == ingredients.Count;
    }
}
