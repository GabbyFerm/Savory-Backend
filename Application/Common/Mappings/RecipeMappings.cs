using Application.DTOs;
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
        Ingredients = recipe.RecipeIngredients.Select(recipeIngredient => recipeIngredient.ToDto()).ToList(),
        CreatedAt = recipe.CreatedAt,
        UpdatedAt = recipe.UpdatedAt
    };

    private static RecipeIngredientDto ToDto(this RecipeIngredient recipeIngredient) => new()
    {
        IngredientId = recipeIngredient.IngredientId,
        IngredientName = recipeIngredient.Ingredient.Name,
        Quantity = recipeIngredient.Quantity,
        Unit = recipeIngredient.Ingredient.Unit
    };
}
