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

    [Theory]
    [InlineData(null, "Lök i ugn")]
    [InlineData("Onion", "Lök i ugn", "Soup")]
    public async Task GetUserRecipes_SearchInSwedish_ShouldAlsoFindTranslatedIngredients(
        string? translatedName, params string[] expectedTitles)
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var context = new ApplicationDbContext(options);

        var userId = Guid.NewGuid();
        var dinner = new Category { Id = Guid.NewGuid(), Name = "Dinner" };
        var soup = CreateRecipe("Soup", dinner, userId);
        soup.RecipeIngredients.Add(new RecipeIngredient { Ingredient = new Ingredient { Id = Guid.NewGuid(), Name = "Onion" } });
        var bread = CreateRecipe("Bread", dinner, userId);
        bread.RecipeIngredients.Add(new RecipeIngredient { Ingredient = new Ingredient { Id = Guid.NewGuid(), Name = "Flour" } });
        context.Recipes.AddRange(soup, bread, CreateRecipe("Lök i ugn", dinner, userId));
        await context.SaveChangesAsync();

        // Act
        var (recipes, totalCount) = await new RecipeRepository(context).GetUserRecipesAsync(
            userId, searchTerm: "lök", categoryId: null, sortBy: "title", sortOrder: "asc", ingredientName: "lök",
            translatedIngredientNames: translatedName == null ? [] : [translatedName]);

        // Assert
        recipes.Select(r => r.Title).Should().Equal(expectedTitles);
        totalCount.Should().Be(expectedTitles.Length);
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
