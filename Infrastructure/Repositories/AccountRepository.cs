using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<string>> DeleteWithContentAsync(ApplicationUser user)
    {
        var recipes = await _context.Recipes
            .Include(r => r.RecipeIngredients)
            .Where(r => r.UserId == user.Id)
            .ToListAsync();

        var ownIngredients = await _context.Ingredients
            .Where(i => i.OwnerId == user.Id)
            .ToListAsync();

        _context.Recipes.RemoveRange(recipes);
        _context.Ingredients.RemoveRange(ownIngredients);
        _context.Users.Remove(user);

        // One save is one transaction, so an account can never be half deleted
        await _context.SaveChangesAsync();

        return recipes
            .Where(r => !string.IsNullOrEmpty(r.ImagePath))
            .Select(r => r.ImagePath!)
            .ToList();
    }
}
