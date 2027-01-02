using Application.DTOs;

namespace Application.Recipes.Commands;

/// <summary>
/// The fields a user fills in, both for a new recipe and when a recipe is edited
/// </summary>
public interface IRecipeFields
{
    string Title { get; }
    string Description { get; }
    string Instructions { get; }
    int PrepTime { get; }
    int CookTime { get; }
    int Servings { get; }
    Guid CategoryId { get; }
    List<RecipeIngredientCreateDto> Ingredients { get; }
}
