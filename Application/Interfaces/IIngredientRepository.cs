using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// Reads ingredients that a user may see: the shared ones and the user's own.
/// </summary>
public interface IIngredientRepository : IGenericRepository<Ingredient>
{
    /// <summary>
    /// Lists the ingredients the user may see in alphabetical order, with an optional search on the name.
    /// With onlyOwn, the shared ingredients are left out
    /// </summary>
    Task<List<Ingredient>> ListForUserAsync(Guid userId, string? searchTerm, bool onlyOwn = false);

    /// <summary>
    /// Gets one ingredient, or null if it does not exist or belongs to someone else
    /// </summary>
    Task<Ingredient?> GetByIdForUserAsync(Guid ingredientId, Guid userId);

    /// <summary>
    /// Gets an ingredient by name, or null if the user can't see one with that name
    /// </summary>
    Task<Ingredient?> GetByNameForUserAsync(string name, Guid userId);

    /// <summary>
    /// Checks that every ingredient exists and may be used by the user
    /// </summary>
    Task<bool> AreAllAvailableToUserAsync(IEnumerable<Guid> ingredientIds, Guid userId);

    /// <summary>
    /// Counts the recipes that use the ingredient
    /// </summary>
    Task<int> CountRecipesWithIngredientAsync(Guid ingredientId);
}
