using Domain.Entities;

namespace Application.Interfaces;

public interface IRecipeRepository : IGenericRepository<Domain.Entities.Recipe>
{
    /// <summary>
    /// Gets paginated recipes for a specific user with optional filtering and sorting
    /// </summary>
    /// <param name="userId">The user's ID</param>
    /// <param name="searchTerm">Optional search term for recipe title</param>
    /// <param name="categoryId">Optional category filter</param>
    /// <param name="sortBy">Optional sort field (title, categoryname, createddate, cooktime)</param>
    /// <param name="sortOrder">Optional sort order (asc, desc)</param>
    /// <param name="ingredientName">Optional ingredient name filter</param>
    /// <param name="pageNumber">Page number (implementation defaults to 1)</param>
    /// <param name="pageSize">Page size (implementation defaults to 10)</param>
    /// <param name="translatedIngredientNames">Ingredients that match the search in another language, by their exact names</param>
    /// <returns>Tuple containing recipes for the page and total count</returns>
    Task<(IEnumerable<Recipe> recipes, int totalCount)> GetUserRecipesAsync(
        Guid userId,
        string? searchTerm,
        Guid? categoryId,
        string? sortBy,
        string? sortOrder,
        string? ingredientName,
        int pageNumber,
        int pageSize,
        IReadOnlyCollection<string>? translatedIngredientNames = null);
    Task<Domain.Entities.Recipe?> GetRecipeWithDetailsAsync(Guid recipeId);

    // Dashboard statistics methods

    /// Gets the total number of recipes for a user
    Task<int> GetUserRecipeCountAsync(Guid userId);

    /// Gets the most recent recipes for a user
    Task<IEnumerable<Domain.Entities.Recipe>> GetRecentRecipesAsync(Guid userId, int count = 5);

    /// Gets recipe count grouped by category for a user
    Task<Dictionary<Guid, int>> GetRecipeCountByCategoryAsync(Guid userId);

    /// Gets the average cook time for all user's recipes
    Task<double> GetAverageCookTimeAsync(Guid userId);

    /// Gets the average total time (prep + cook) for all user's recipes
    Task<double> GetAverageTotalTimeAsync(Guid userId);
}