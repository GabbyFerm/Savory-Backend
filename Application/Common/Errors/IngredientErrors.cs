using Application.Common.Models;
using Application.Ingredients;

namespace Application.Common.Errors;

/// <summary>
/// Errors about the ingredients that users can choose from
/// </summary>
public static class IngredientErrors
{
    /// <summary>
    /// Also used for someone else's ingredient, so nobody can find out that it exists
    /// </summary>
    public static readonly AppError NotFound = new("ingredient.notFound", "Ingredient not found", ErrorType.NotFound);

    public static readonly AppError IdMissing = new("ingredient.idMissing", "Ingredient ID is required");

    public static readonly AppError NameMissing = new("ingredient.nameMissing", "Ingredient name is required");

    public static readonly AppError NameTooLong =
        new("ingredient.nameTooLong", "Ingredient name must not exceed 100 characters");

    public static readonly AppError UnitMissing = new("ingredient.unitMissing", "Unit is required");

    public static readonly AppError UnitTooLong = new("ingredient.unitTooLong", "Unit must not exceed 20 characters");

    public static readonly AppError UnitInvalid =
        new("ingredient.unitInvalid", $"Unit must be one of: {string.Join(", ", IngredientUnits.All)}");

    public static readonly AppError SharedCannotBeChanged =
        new("ingredient.sharedCannotBeChanged", "Shared ingredients can't be changed", ErrorType.Forbidden);

    public static readonly AppError SharedCannotBeRemoved =
        new("ingredient.sharedCannotBeRemoved", "Shared ingredients can't be removed", ErrorType.Forbidden);

    public static AppError AlreadyExists(string name) =>
        new("ingredient.alreadyExists", $"Ingredient '{name}' already exists", ErrorType.Conflict)
        {
            Values = new Dictionary<string, object> { ["name"] = name }
        };

    public static AppError UsedInRecipes(string name, int recipeCount)
    {
        var recipes = recipeCount == 1 ? "1 recipe" : $"{recipeCount} recipes";

        return new("ingredient.usedInRecipes", $"'{name}' is used in {recipes}. Remove it from there first.", ErrorType.Conflict)
        {
            Values = new Dictionary<string, object> { ["name"] = name, ["count"] = recipeCount }
        };
    }
}
