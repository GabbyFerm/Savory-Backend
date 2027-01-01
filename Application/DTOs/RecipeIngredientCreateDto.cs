namespace Application.DTOs;

/// <summary>
/// DTO for adding ingredients to a recipe
/// </summary>
public class RecipeIngredientCreateDto
{
    /// <summary>
    /// Ingredient ID (must exist in database)
    /// </summary>
    public Guid IngredientId { get; set; }

    /// <summary>
    /// Quantity of ingredient
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// Unit in this recipe (tsp, as needed, etc.). Leave it out to use the ingredient's usual unit
    /// </summary>
    public string? Unit { get; set; }
}