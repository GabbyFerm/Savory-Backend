using Application.Common.Models;
using Application.DTOs;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks the /api/v1 addresses, and that the old ones still work until the frontend has moved
/// </summary>
public class RouteTests : IntegrationTestBase
{
    public RouteTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Theory]
    [InlineData("/api/v1/recipes")]
    [InlineData("/api/v1/categories")]
    [InlineData("/api/v1/ingredients")]
    [InlineData("/api/v1/profile")]
    [InlineData("/api/v1/dashboard/stats")]
    [InlineData("/api/recipe")]
    [InlineData("/api/Recipe")]
    [InlineData("/api/category")]
    [InlineData("/api/ingredient")]
    [InlineData("/api/profile")]
    [InlineData("/api/dashboard/stats")]
    public async Task Get_OnNewAndOldAddress_ShouldReturnOk(string address)
    {
        await LogInAsNewUserAsync();

        var response = await Client.GetAsync(address);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task OldAddress_ShouldKeepTheQueryString()
    {
        await LogInAsNewUserAsync();

        var page = await Client.GetFromJsonAsync<PagedResult<RecipeDto>>("/api/recipe?pageNumber=2&pageSize=5");

        page!.PageNumber.Should().Be(2);
        page.PageSize.Should().Be(5);
    }

    [Theory]
    [InlineData("/api/v1/ingredients")]
    [InlineData("/api/ingredient")]
    public async Task Create_ShouldReturnTheNewAddressOfWhatWasCreated(string address)
    {
        await LogInAsNewUserAsync();

        var response = await Client.PostAsJsonAsync(address, new { name = CreateUniqueName(), unit = "g" });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location!.AbsolutePath.Should().StartWith("/api/v1/ingredients/");
        (await Client.GetAsync(response.Headers.Location)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Swagger_ShouldOnlyShowTheNewAddresses()
    {
        // Swagger is only turned on in Development and Production, and the tests run as Development
        var swagger = await Client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");

        var addresses = swagger.GetProperty("paths").EnumerateObject().Select(path => path.Name);

        addresses.Should().NotBeEmpty().And.OnlyContain(address => address.StartsWith("/api/v1/"));
    }

    private async Task LogInAsNewUserAsync()
    {
        var userName = CreateUniqueName();
        var user = await RegisterUserAsync(userName, $"{userName}@example.com", "Test123");
        SetAuthorizationHeader(user.AccessToken);
    }

    private static string CreateUniqueName() => $"user{Guid.NewGuid():N}"[..16];
}
