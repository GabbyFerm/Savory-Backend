using Application.DTOs;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Net;
using System.Net.Http.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks that a recipe keeps its ingredients in the order the user typed them
/// </summary>
public class IngredientOrderTests : IntegrationTestBase
{
    private const string RecipesUrl = "/api/v1/recipes";

    // Sorted from the highest id to the lowest, because the database itself sorts from the lowest
    private static readonly Guid[] TypedOrder = SeedData.Ingredients
        .Select(ingredient => ingredient.Id)
        .OrderDescending()
        .Take(4)
        .ToArray();

    public IngredientOrderTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task CreateRecipe_ShouldKeepTheTypedOrder()
    {
        await LogInAsync();

        var recipe = await CreateRecipeAsync(TypedOrder);

        (await GetIngredientIdsAsync(recipe.Id)).Should().Equal(TypedOrder);
    }

    [Fact]
    public async Task UpdateRecipe_ShouldSaveTheNewOrder()
    {
        await LogInAsync();
        var recipe = await CreateRecipeAsync(TypedOrder);
        // The last ingredient goes first, and the second one is removed
        Guid[] newOrder = [TypedOrder[3], TypedOrder[0], TypedOrder[2]];

        var response = await Client.PutAsJsonAsync($"{RecipesUrl}/{recipe.Id}", CreateBody(newOrder, recipe.Id));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await GetIngredientIdsAsync(recipe.Id)).Should().Equal(newOrder);
    }

    // The database in the other tests is in memory and has no default values, so they can't find this bug:
    // in SQL Server an ingredient that was moved to the first place kept its old position
    [Fact]
    public void Position_ShouldAlwaysBeSavedFromTheCode()
    {
        // Only the model is read, so the database is never contacted
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=not-used;Database=not-used")
            .Options;
        using var context = new ApplicationDbContext(options);

        var position = context.Model
            .FindEntityType(typeof(RecipeIngredient))!
            .FindProperty(nameof(RecipeIngredient.Position))!;

        position.ValueGenerated.Should().Be(ValueGenerated.Never);
    }

    private async Task<IEnumerable<Guid>> GetIngredientIdsAsync(Guid recipeId)
    {
        var recipe = await Client.GetFromJsonAsync<RecipeDto>($"{RecipesUrl}/{recipeId}");
        return recipe!.Ingredients.Select(ingredient => ingredient.IngredientId);
    }

    private async Task<RecipeDto> CreateRecipeAsync(Guid[] ingredientIds)
    {
        var response = await Client.PostAsJsonAsync(RecipesUrl, CreateBody(ingredientIds));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<RecipeDto>())!;
    }

    private static object CreateBody(Guid[] ingredientIds, Guid? id = null) => new
    {
        id,
        title = "Soup",
        instructions = "Boil",
        servings = 2,
        categoryId = SeedData.Categories.First().Id,
        ingredients = ingredientIds.Select(ingredientId => new { ingredientId, quantity = 1, unit = "g" })
    };

    private async Task LogInAsync()
    {
        var userName = $"user{Guid.NewGuid():N}"[..16];
        var user = await RegisterUserAsync(userName, $"{userName}@example.com", "Test123");
        SetAuthorizationHeader(user.AccessToken);
    }
}
