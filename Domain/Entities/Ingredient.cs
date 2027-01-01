using Domain.Common;

namespace Domain.Entities;

public class Ingredient : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;  // "g", "ml", "pcs"

    /// <summary>
    /// The user who made the ingredient. Empty means a shared ingredient that everyone can use.
    /// </summary>
    public Guid? OwnerId { get; set; }

    // Navigation
    public ApplicationUser? Owner { get; set; }
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}