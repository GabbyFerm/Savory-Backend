using Application.DTOs;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks that shared ingredients are for everyone, and that user-made ones stay private
/// </summary>
public class PrivateIngredientTests : IntegrationTestBase
{
    private const string IngredientsUrl = "/api/v1/ingredients";
    private const string RecipesUrl = "/api/v1/recipes";

    public PrivateIngredientTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetIngredients_ShouldReturnSharedAndOwnButNotOtherUsersIngredients()
    {
        await LogInAsNewUserAsync();
        var otherUsersIngredient = await CreateIngredientAsync("Secret spice");
        await LogInAsNewUserAsync();
        var ownIngredient = await CreateIngredientAsync("Oat milk");

        var ingredients = await Client.GetFromJsonAsync<List<IngredientDto>>(IngredientsUrl);

        ingredients.Should().Contain(i => i.Name == "Pasta");
        ingredients.Should().Contain(i => i.Id == ownIngredient.Id);
        ingredients.Should().NotContain(i => i.Id == otherUsersIngredient.Id);
    }

    [Fact]
    public async Task SearchIngredients_ShouldNotFindOtherUsersIngredients()
    {
        await LogInAsNewUserAsync();
        await CreateIngredientAsync("Dragon fruit");
        await LogInAsNewUserAsync();

        var found = await Client.GetFromJsonAsync<List<IngredientDto>>($"{IngredientsUrl}?searchTerm=dragon");

        found.Should().BeEmpty();
    }

    [Fact]
    public async Task GetIngredientById_ShouldReturn404ForOtherUsersIngredient()
    {
        await LogInAsNewUserAsync();
        var ingredient = await CreateIngredientAsync("Saffron");
        var ownResponse = await Client.GetAsync($"{IngredientsUrl}/{ingredient.Id}");
        await LogInAsNewUserAsync();

        var otherResponse = await Client.GetAsync($"{IngredientsUrl}/{ingredient.Id}");

        ownResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        otherResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateIngredient_ShouldOnlyConflictWithSharedAndOwnNames()
    {
        await LogInAsNewUserAsync();
        await CreateIngredientAsync("Tofu");
        await LogInAsNewUserAsync();

        // Another user's "Tofu" must not be noticeable
        await CreateIngredientAsync("Tofu");

        (await PostIngredientAsync("tofu")).StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await PostIngredientAsync("pasta")).StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task SaveRecipe_ShouldRejectOtherUsersAndUnknownIngredients()
    {
        await LogInAsNewUserAsync();
        var otherUsersIngredient = await CreateIngredientAsync("Truffle");
        await LogInAsNewUserAsync();
        var ownIngredient = await CreateIngredientAsync("Miso");
        var categories = await Client.GetFromJsonAsync<List<CategoryWithCountDto>>("/api/v1/categories");
        var categoryId = categories!.First().Id;

        // Own ingredient works when creating and updating
        var createResponse = await Client.PostAsJsonAsync(RecipesUrl, CreateRecipeBody(categoryId, ownIngredient.Id));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var recipe = await createResponse.Content.ReadFromJsonAsync<RecipeDto>();
        var recipeUrl = $"{RecipesUrl}/{recipe!.Id}";

        foreach (var forbiddenId in new[] { otherUsersIngredient.Id, Guid.NewGuid() })
        {
            var body = CreateRecipeBody(categoryId, ownIngredient.Id, forbiddenId);

            (await Client.PostAsJsonAsync(RecipesUrl, body)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await Client.PutAsJsonAsync(recipeUrl, body)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        // The rejected updates changed nothing
        var savedRecipe = await Client.GetFromJsonAsync<RecipeDto>(recipeUrl);
        savedRecipe!.Ingredients.Should().ContainSingle(i => i.IngredientId == ownIngredient.Id);
    }

    private static object CreateRecipeBody(Guid categoryId, params Guid[] ingredientIds) => new
    {
        title = "Test Recipe",
        description = "Test Description",
        instructions = "Test Instructions",
        prepTime = 10,
        cookTime = 20,
        servings = 4,
        categoryId,
        ingredients = ingredientIds.Select(ingredientId => new { ingredientId, quantity = 1 })
    };

    private Task<HttpResponseMessage> PostIngredientAsync(string name) =>
        Client.PostAsJsonAsync(IngredientsUrl, new { name, unit = "g" });

    private async Task<IngredientDto> CreateIngredientAsync(string name)
    {
        var response = await PostIngredientAsync(name);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<IngredientDto>())!;
    }

    private async Task LogInAsNewUserAsync()
    {
        var userName = $"user{Guid.NewGuid():N}"[..16];
        var user = await RegisterUserAsync(userName, $"{userName}@example.com", "Test123");
        SetAuthorizationHeader(user.AccessToken);
    }
}
