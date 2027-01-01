using Application.DTOs;
using FluentAssertions;
using Infrastructure.Data;
using System.Net;
using System.Net.Http.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks that the same ingredient can have different units in different recipes
/// </summary>
public class RecipeUnitTests : IntegrationTestBase
{
    private const string RecipesUrl = "/api/v1/recipes";
    private static readonly Guid SaltId = SeedData.Ingredients.Single(i => i.Name == "Salt").Id;

    public RecipeUnitTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task SaveRecipe_ShouldKeepTheUnitOfEachRecipe()
    {
        await LogInAsync();

        var withTeaspoon = await CreateRecipeAsync(quantity: 1, unit: "tsp");
        var asNeeded = await CreateRecipeAsync(quantity: 5, unit: "as needed");
        var withoutUnit = await CreateRecipeAsync(quantity: 0, unit: null);

        ShouldHaveSalt(withTeaspoon, 1, "tsp");
        ShouldHaveSalt(asNeeded, 0, "as needed"); // The amount means nothing here, so it is not saved
        ShouldHaveSalt(withoutUnit, 0, "to taste"); // Salt's usual unit
    }

    [Fact]
    public async Task UpdateRecipe_ShouldChangeTheUnit()
    {
        await LogInAsync();
        var recipe = await CreateRecipeAsync(quantity: 1, unit: "tsp");
        var recipeUrl = $"{RecipesUrl}/{recipe.Id}";

        var response = await Client.PutAsJsonAsync(recipeUrl, CreateBody(recipe.CategoryId, 2, "tbsp", recipe.Id));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        ShouldHaveSalt((await Client.GetFromJsonAsync<RecipeDto>(recipeUrl))!, 2, "tbsp");
    }

    private static void ShouldHaveSalt(RecipeDto recipe, decimal quantity, string unit)
    {
        var salt = recipe.Ingredients.Should().ContainSingle().Subject;
        salt.Quantity.Should().Be(quantity);
        salt.Unit.Should().Be(unit);
    }

    private async Task<RecipeDto> CreateRecipeAsync(decimal quantity, string? unit)
    {
        var categoryId = SeedData.Categories.First().Id;
        var response = await Client.PostAsJsonAsync(RecipesUrl, CreateBody(categoryId, quantity, unit));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<RecipeDto>())!;
    }

    private static object CreateBody(Guid categoryId, decimal quantity, string? unit, Guid? id = null) => new
    {
        id,
        title = "Soup",
        instructions = "Boil",
        servings = 2,
        categoryId,
        ingredients = new[] { new { ingredientId = SaltId, quantity, unit } }
    };

    private async Task LogInAsync()
    {
        var userName = $"user{Guid.NewGuid():N}"[..16];
        var user = await RegisterUserAsync(userName, $"{userName}@example.com", "Test123");
        SetAuthorizationHeader(user.AccessToken);
    }
}
