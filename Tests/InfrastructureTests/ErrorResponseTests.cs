using Application.DTOs;
using Application.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks that every kind of error uses the ProblemDetails format and the right status code
/// </summary>
public class ErrorResponseTests : IntegrationTestBase
{
    private const string ValidPassword = "Test123";
    private readonly CustomWebApplicationFactory _factory;

    public ErrorResponseTests(CustomWebApplicationFactory factory) : base(factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShouldReturn401()
    {
        var user = await RegisterUniqueUserAsync();

        var response = await Client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = user.User.Email, password = "WrongPassword1" });

        var problem = await ReadProblemAsync(response, HttpStatusCode.Unauthorized);
        problem.Detail.Should().Be("Invalid email or password");
        GetCode(problem).Should().Be("user.invalidLogin");
    }

    [Fact]
    public async Task Refresh_WithInvalidToken_ShouldReturn401()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/refresh",
            new { accessToken = "not-a-token", refreshToken = "not-a-token" });

        await ReadProblemAsync(response, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ShouldReturn401()
    {
        var response = await Client.GetAsync("/api/v1/recipes");

        await ReadProblemAsync(response, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_WithTakenEmail_ShouldReturn409()
    {
        var user = await RegisterUniqueUserAsync();

        var response = await Client.PostAsJsonAsync("/api/v1/auth/register",
            new { userName = CreateUniqueName(), email = user.User.Email, password = ValidPassword });

        await ReadProblemAsync(response, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_WithTakenUserName_ShouldReturn409()
    {
        var user = await RegisterUniqueUserAsync();

        var response = await Client.PostAsJsonAsync("/api/v1/auth/register",
            new { userName = user.User.UserName, email = $"{CreateUniqueName()}@example.com", password = ValidPassword });

        // ASP.NET Identity finds this one, so it checks that its errors are translated to ours
        var problem = await ReadProblemAsync(response, HttpStatusCode.Conflict);
        GetCode(problem).Should().Be("user.userNameTaken");
    }

    [Fact]
    public async Task Register_WithSpaceInUserName_ShouldReturn400WithCode()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/register",
            new { userName = "Anna Svensson", email = $"{CreateUniqueName()}@example.com", password = ValidPassword });

        var problem = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        GetCode(problem).Should().Be("user.userNameInvalid");
    }

    [Fact]
    public async Task Register_WithSwedishLettersInUserName_ShouldWork()
    {
        var userName = $"Åsa-Örjan-{Guid.NewGuid():N}"[..20];

        var user = await RegisterUserAsync(userName, $"{CreateUniqueName()}@example.com", ValidPassword);

        user.User.UserName.Should().Be(userName);

        // The same name in small letters is taken
        var response = await Client.PostAsJsonAsync("/api/v1/auth/register",
            new { userName = userName.ToLowerInvariant(), email = $"{CreateUniqueName()}@example.com", password = ValidPassword });
        var problem = await ReadProblemAsync(response, HttpStatusCode.Conflict);
        GetCode(problem).Should().Be("user.userNameTaken");
    }

    [Fact]
    public async Task CreateIngredient_ThatExists_ShouldReturnCodeWithItsName()
    {
        await LogInAsNewUserAsync();
        var ingredient = new { name = $"Salt {Guid.NewGuid()}", unit = "g" };
        await Client.PostAsJsonAsync("/api/v1/ingredients", ingredient);

        var response = await Client.PostAsJsonAsync("/api/v1/ingredients", ingredient);

        var problem = await ReadProblemAsync(response, HttpStatusCode.Conflict);
        GetCode(problem).Should().Be("ingredient.alreadyExists");
        var values = (JsonElement)problem.Extensions["values"]!;
        values.GetProperty("name").GetString().Should().Be(ingredient.name);
    }

    [Fact]
    public async Task CreateRecipe_WithTooLongDescription_ShouldReturnCodesPerField()
    {
        await LogInAsNewUserAsync();

        var response = await Client.PostAsJsonAsync("/api/v1/recipes",
            new { title = "", description = new string('a', 1001), instructions = "Boil", servings = 1 });

        var problem = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        var errorCodes = (JsonElement)problem.Extensions["errorCodes"]!;
        errorCodes.GetProperty("title")[0].GetProperty("code").GetString().Should().Be("recipe.titleMissing");

        var descriptionError = errorCodes.GetProperty("description")[0];
        descriptionError.GetProperty("code").GetString().Should().Be("recipe.descriptionTooLong");
        descriptionError.GetProperty("values").GetProperty("maxLength").GetInt32().Should().Be(1000);
    }

    [Fact]
    public async Task ChangePassword_WithInvalidFields_ShouldReturn400WithMessagesPerField()
    {
        await LogInAsNewUserAsync();

        var response = await Client.PutAsJsonAsync("/api/v1/profile/password",
            new { currentPassword = ValidPassword, newPassword = "NewPass123", confirmPassword = "Different123" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Should().ContainKey("confirmPassword");
    }

    [Fact]
    public async Task ChangePassword_WithWrongCurrentPassword_ShouldReturn400()
    {
        await LogInAsNewUserAsync();

        // Not 401, because the user is logged in and the frontend would try to log in again
        var response = await Client.PutAsJsonAsync("/api/v1/profile/password",
            new { currentPassword = "WrongPassword1", newPassword = "NewPass123", confirmPassword = "NewPass123" });

        await ReadProblemAsync(response, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Request_WithoutBody_ShouldReturn400()
    {
        var response = await Client.PostAsync("/api/v1/auth/login",
            new StringContent("", new MediaTypeHeaderValue("application/json")));

        await ReadProblemAsync(response, HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("GET", "/api/v1/recipes/{0}")]
    [InlineData("DELETE", "/api/v1/recipes/{0}")]
    [InlineData("DELETE", "/api/v1/recipes/{0}/image")]
    [InlineData("GET", "/api/v1/ingredients/{0}")]
    [InlineData("GET", "/api/v1/no-such-endpoint/{0}")]
    public async Task Request_ForSomethingMissing_ShouldReturn404(string method, string path)
    {
        await LogInAsNewUserAsync();
        var request = new HttpRequestMessage(new HttpMethod(method), string.Format(path, Guid.NewGuid()));

        var response = await Client.SendAsync(request);

        await ReadProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UnexpectedError_ShouldReturn500WithoutInternalDetails()
    {
        const string secretMessage = "Secret database details";
        var brokenRepository = new Mock<IIngredientRepository>();
        brokenRepository.Setup(repository => repository.GetByNameForUserAsync(It.IsAny<string>(), It.IsAny<Guid>()))
            .ThrowsAsync(new Exception(secretMessage));

        // The same API, but with a repository that always fails
        using var brokenFactory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddScoped(_ => brokenRepository.Object)));
        using var client = brokenFactory.CreateClient();
        var user = await RegisterUniqueUserAsync();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.AccessToken);

        var response = await client.PostAsJsonAsync("/api/v1/ingredients", new { name = "Salt", unit = "g" });

        var problem = await ReadProblemAsync(response, HttpStatusCode.InternalServerError);
        GetCode(problem).Should().Be("general.unexpected");
        (await response.Content.ReadAsStringAsync()).Should().NotContain(secretMessage);
    }

    /// <summary>
    /// Checks the status code and the format, and returns the error
    /// </summary>
    private static async Task<ProblemDetails> ReadProblemAsync(HttpResponseMessage response, HttpStatusCode expectedStatus)
    {
        response.StatusCode.Should().Be(expectedStatus);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Status.Should().Be((int)expectedStatus);
        problem.Title.Should().NotBeNullOrEmpty();
        return problem;
    }

    /// <summary>
    /// The code that the frontend uses to show the error in another language
    /// </summary>
    private static string? GetCode(ProblemDetails problem) => problem.Extensions["code"]?.ToString();

    private async Task LogInAsNewUserAsync()
    {
        var user = await RegisterUniqueUserAsync();
        SetAuthorizationHeader(user.AccessToken);
    }

    private Task<AuthResponseDto> RegisterUniqueUserAsync()
    {
        var userName = CreateUniqueName();
        return RegisterUserAsync(userName, $"{userName}@example.com", ValidPassword);
    }

    private static string CreateUniqueName() => $"user{Guid.NewGuid():N}"[..16];
}
