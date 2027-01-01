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

    [Fact]
    public async Task GetIngredients_WithOnlyOwn_ShouldLeaveOutSharedIngredientsAndSortByName()
    {
        await LogInAsNewUserAsync();
        await CreateIngredientAsync("Zucchini");
        await CreateIngredientAsync("Amaranth");

        var ingredients = await Client.GetFromJsonAsync<List<IngredientDto>>($"{IngredientsUrl}?onlyOwn=true");

        ingredients!.Select(i => i.Name).Should().Equal("Amaranth", "Zucchini");
    }

    [Fact]
    public async Task RenameIngredient_ShouldShowNewNameInRecipes()
    {
        await LogInAsNewUserAsync();
        var ingredient = await CreateIngredientAsync("Tomatoe paste");
        var recipeUrl = await CreateRecipeAsync(ingredient.Id);

        var response = await RenameIngredientAsync(ingredient.Id, " Tomato paste ");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipe = await Client.GetFromJsonAsync<RecipeDto>(recipeUrl);
        recipe!.Ingredients.Should().ContainSingle(i => i.IngredientName == "Tomato paste");
    }

    [Fact]
    public async Task RenameIngredient_ShouldOnlyConflictWithOtherVisibleNames()
    {
        await LogInAsNewUserAsync();
        await CreateIngredientAsync("Tempeh");
        await LogInAsNewUserAsync();
        var ingredient = await CreateIngredientAsync("seitan");
        await CreateIngredientAsync("Kimchi");

        // A shared name and another own name are taken
        (await RenameIngredientAsync(ingredient.Id, "pasta")).StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await RenameIngredientAsync(ingredient.Id, "KIMCHI")).StatusCode.Should().Be(HttpStatusCode.Conflict);

        // Its own name with a capital letter is fine, and another user's name must not be noticeable
        (await RenameIngredientAsync(ingredient.Id, "Seitan")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await RenameIngredientAsync(ingredient.Id, "Tempeh")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task RenameIngredient_ShouldRejectEmptyName(string newName)
    {
        await LogInAsNewUserAsync();
        var ingredient = await CreateIngredientAsync("Nori");

        (await RenameIngredientAsync(ingredient.Id, newName)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteIngredient_ShouldOnlyWorkWhenNoRecipeUsesIt()
    {
        await LogInAsNewUserAsync();
        var ingredient = await CreateIngredientAsync("Harissa");
        var ingredientUrl = $"{IngredientsUrl}/{ingredient.Id}";
        var recipeUrl = await CreateRecipeAsync(ingredient.Id);

        var responseWhileUsed = await Client.DeleteAsync(ingredientUrl);

        responseWhileUsed.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await responseWhileUsed.Content.ReadAsStringAsync()).Should().Contain("used in 1 recipe.");
        var recipe = await Client.GetFromJsonAsync<RecipeDto>(recipeUrl);
        recipe!.Ingredients.Should().ContainSingle();

        // When the recipe uses something else, nothing depends on the ingredient any more
        var replacement = await CreateIngredientAsync("Sambal");
        var updateResponse = await Client.PutAsJsonAsync(recipeUrl, new
        {
            recipe.Id,
            recipe.Title,
            recipe.Instructions,
            recipe.Servings,
            recipe.CategoryId,
            ingredients = new[] { new { ingredientId = replacement.Id, quantity = 1 } }
        });
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        (await Client.DeleteAsync(ingredientUrl)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Client.GetAsync(ingredientUrl)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ChangeIngredient_ShouldBeRefusedForSharedAndOtherUsersIngredients()
    {
        await LogInAsNewUserAsync();
        var otherUsersIngredient = await CreateIngredientAsync("Sumac");
        await LogInAsNewUserAsync();
        var ingredients = await Client.GetFromJsonAsync<List<IngredientDto>>(IngredientsUrl);
        var sharedIngredient = ingredients!.First(i => i.Name == "Pasta");

        (await RenameIngredientAsync(sharedIngredient.Id, "Noodles")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await Client.DeleteAsync($"{IngredientsUrl}/{sharedIngredient.Id}")).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // The user can't see this one, so the answer must not reveal that it exists
        (await RenameIngredientAsync(otherUsersIngredient.Id, "Mine")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Client.DeleteAsync($"{IngredientsUrl}/{otherUsersIngredient.Id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private Task<HttpResponseMessage> RenameIngredientAsync(Guid ingredientId, string name) =>
        Client.PatchAsJsonAsync($"{IngredientsUrl}/{ingredientId}", new { name });

    /// <summary>
    /// Saves a recipe with the ingredient and returns the recipe's address
    /// </summary>
    private async Task<string> CreateRecipeAsync(Guid ingredientId)
    {
        var categories = await Client.GetFromJsonAsync<List<CategoryWithCountDto>>("/api/v1/categories");
        var response = await Client.PostAsJsonAsync(RecipesUrl, CreateRecipeBody(categories!.First().Id, ingredientId));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var recipe = await response.Content.ReadFromJsonAsync<RecipeDto>();
        return $"{RecipesUrl}/{recipe!.Id}";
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
