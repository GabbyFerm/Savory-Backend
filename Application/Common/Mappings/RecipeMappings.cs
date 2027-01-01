using Application.DTOs;
using Application.Ingredients;
using Domain.Entities;

namespace Application.Common.Mappings;

/// <summary>
/// Turns recipes into the objects that the API sends out
/// </summary>
public static class RecipeMappings
{
    /// <summary>
    /// The recipe's category must be loaded. Ingredients that are not loaded give an empty list
    /// </summary>
    public static RecipeDto ToDto(this Recipe recipe) => new()
    {
        Id = recipe.Id,
        Title = recipe.Title,
        Description = recipe.Description,
        Instructions = recipe.Instructions,
        PrepTime = recipe.PrepTime,
        CookTime = recipe.CookTime,
        Servings = recipe.Servings,
        ImagePath = recipe.ImagePath,
        CategoryId = recipe.CategoryId,
        CategoryName = recipe.Category.Name,
        // The database gives the rows back in any order, so they are sorted into the user's order here
        Ingredients = recipe.RecipeIngredients
            .OrderBy(recipeIngredient => recipeIngredient.Position)
            .Select(recipeIngredient => recipeIngredient.ToDto())
            .ToList(),
        CreatedAt = recipe.CreatedAt,
        UpdatedAt = recipe.UpdatedAt
    };

    private static RecipeIngredientDto ToDto(this RecipeIngredient recipeIngredient) => new()
    {
        IngredientId = recipeIngredient.IngredientId,
        IngredientName = recipeIngredient.Ingredient.Name,
        Quantity = recipeIngredient.Quantity,
        Unit = recipeIngredient.Unit ?? recipeIngredient.Ingredient.Unit
    };

    /// <summary>
    /// Turns the ingredient rows from a request into what is saved with the recipe, and remembers their order
    /// </summary>
    public static IEnumerable<RecipeIngredient> ToEntities(
        this IEnumerable<RecipeIngredientCreateDto> ingredientDtos, Guid recipeId) =>
        ingredientDtos.Select((ingredientDto, position) => ingredientDto.ToEntity(recipeId, position));

    private static RecipeIngredient ToEntity(
        this RecipeIngredientCreateDto ingredientDto, Guid recipeId, int position) => new()
        {
            RecipeId = recipeId,
            IngredientId = ingredientDto.IngredientId,
            // "As needed" has no amount, so a number that was sent by mistake is not saved
            Quantity = IngredientUnits.HasNoQuantity(ingredientDto.Unit) ? 0 : ingredientDto.Quantity,
            Unit = ingredientDto.Unit?.ToLowerInvariant(),
            Position = position
        };
}
