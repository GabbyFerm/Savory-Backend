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

    /// <summary>
    /// Shared ingredients belong to everyone, so no user may change them
    /// </summary>
    public bool IsShared => OwnerId == null;

    // Navigation
    public ApplicationUser? Owner { get; set; }
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}