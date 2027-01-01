namespace Domain.Entities;

public class RecipeIngredient
{
    public Guid RecipeId { get; set; }
    public Guid IngredientId { get; set; }
    public decimal Quantity { get; set; }

    /// <summary>
    /// The unit in this recipe, such as "tsp" or "as needed". Empty means the ingredient's usual unit.
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// The ingredient's place in the recipe's list. The first one is 0
    /// </summary>
    public int Position { get; set; }

    // Navigation
    public Recipe Recipe { get; set; } = null!;
    public Ingredient Ingredient { get; set; } = null!;
}