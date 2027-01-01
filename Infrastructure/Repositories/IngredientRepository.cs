using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class IngredientRepository : GenericRepository<Ingredient>, IIngredientRepository
{
    public IngredientRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Ingredient>> ListForUserAsync(Guid userId, string? searchTerm, bool onlyOwn = false)
    {
        var ingredients = VisibleTo(userId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            ingredients = ingredients.Where(i => i.Name.ToLower().Contains(lowerSearchTerm));
        }

        if (onlyOwn)
        {
            ingredients = ingredients.Where(i => i.OwnerId == userId);
        }

        return await ingredients.OrderBy(i => i.Name).ToListAsync();
    }

    public async Task<Ingredient?> GetByIdForUserAsync(Guid ingredientId, Guid userId)
    {
        return await VisibleTo(userId).FirstOrDefaultAsync(i => i.Id == ingredientId);
    }

    public async Task<Ingredient?> GetByNameForUserAsync(string name, Guid userId)
    {
        var lowerName = name.ToLower();
        return await VisibleTo(userId)
            .FirstOrDefaultAsync(i => i.Name.ToLower() == lowerName);
    }

    public async Task<bool> AreAllAvailableToUserAsync(IEnumerable<Guid> ingredientIds, Guid userId)
    {
        var uniqueIds = ingredientIds.Distinct().ToList();
        var availableCount = await VisibleTo(userId).CountAsync(i => uniqueIds.Contains(i.Id));

        // A lower count means that an id is unknown or belongs to someone else
        return availableCount == uniqueIds.Count;
    }

    public async Task<int> CountRecipesWithIngredientAsync(Guid ingredientId)
    {
        return await _context.RecipeIngredients.CountAsync(ri => ri.IngredientId == ingredientId);
    }

    /// <summary>
    /// The one place that decides who may see an ingredient: no owner means shared with everyone
    /// </summary>
    private IQueryable<Ingredient> VisibleTo(Guid userId)
    {
        return _dbSet.Where(i => i.OwnerId == null || i.OwnerId == userId);
    }
}
