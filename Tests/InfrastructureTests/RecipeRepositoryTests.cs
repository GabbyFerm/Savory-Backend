using Domain.Entities;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.InfrastructureTests;

public class RecipeRepositoryTests
{
    [Theory]
    [InlineData("asc", "Apple pie", "Brownie", "Soup")]
    [InlineData("desc", "Soup", "Apple pie", "Brownie")]
    public async Task GetUserRecipes_SortByCategoryName_ShouldSortByCategoryThenTitle(
        string sortOrder, params string[] expectedTitles)
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var context = new ApplicationDbContext(options);

        var userId = Guid.NewGuid();
        var dessert = new Category { Id = Guid.NewGuid(), Name = "Dessert" };
        var lunch = new Category { Id = Guid.NewGuid(), Name = "Lunch" };
        context.Recipes.AddRange(
            CreateRecipe("Brownie", dessert, userId),
            CreateRecipe("Soup", lunch, userId),
            CreateRecipe("Apple pie", dessert, userId));
        await context.SaveChangesAsync();

        // Act
        var (recipes, _) = await new RecipeRepository(context).GetUserRecipesAsync(
            userId, searchTerm: null, categoryId: null, sortBy: "categoryname", sortOrder, ingredientName: null);

        // Assert
        recipes.Select(r => r.Title).Should().Equal(expectedTitles);
    }

    private static Recipe CreateRecipe(string title, Category category, Guid userId) => new()
    {
        Id = Guid.NewGuid(),
        Title = title,
        Category = category,
        UserId = userId,
        CreatedAt = DateTime.UtcNow
    };
}
