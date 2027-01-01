using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Net;
using System.Net.Http.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks that deleting an account needs the password, and removes that user's data and nothing else
/// </summary>
public class DeleteAccountTests : IntegrationTestBase
{
    private const string DeletionUrl = "/api/v1/profile/deletion";
    private const string ValidPassword = "Test123";
    private const string WrongPassword = "WrongPassword1";
    private const int WrongPasswordsBeforeLockout = 5;

    private readonly CustomWebApplicationFactory _factory;

    public DeleteAccountTests(CustomWebApplicationFactory factory) : base(factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task DeleteAccount_ShouldRemoveTheUserAndEverythingTheUserMade()
    {
        var user = await LogInAsNewUserAsync();
        await AddRecipeWithOwnIngredientAsync(user.User.Id);

        var response = await DeleteAccountAsync(ValidPassword);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await CountContentAsync(user.User.Id)).Should().Be((0, 0, 0));

        // Neither the password nor the saved tokens work any more
        (await TryLoginAsync(user.User.Email)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await Client.GetAsync("/api/v1/profile")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DeleteAccount_ShouldKeepSharedIngredientsAndOtherUsers()
    {
        var otherUser = await LogInAsNewUserAsync();
        await AddRecipeWithOwnIngredientAsync(otherUser.User.Id);
        var sharedCount = await CountSharedIngredientsAsync();
        var user = await LogInAsNewUserAsync();
        await AddRecipeWithOwnIngredientAsync(user.User.Id);

        await DeleteAccountAsync(ValidPassword);

        (await CountContentAsync(otherUser.User.Id)).Should().Be((1, 1, 1));
        (await CountSharedIngredientsAsync()).Should().Be(sharedCount);
    }

    [Fact]
    public async Task DeleteAccount_WithWrongPassword_ShouldReturn400AndKeepEverything()
    {
        var user = await LogInAsNewUserAsync();
        await AddRecipeWithOwnIngredientAsync(user.User.Id);

        // Not 401, because the user is logged in and the frontend would try to log in again
        var response = await DeleteAccountAsync(WrongPassword);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Detail.Should().Be("Incorrect password");
        (await CountContentAsync(user.User.Id)).Should().Be((1, 1, 1));
    }

    [Fact]
    public async Task DeleteAccount_WithTooManyWrongPasswords_ShouldReturn429EvenWithTheRightOne()
    {
        var user = await LogInAsNewUserAsync();
        for (var attempt = 0; attempt < WrongPasswordsBeforeLockout; attempt++)
        {
            await DeleteAccountAsync(WrongPassword);
        }

        var response = await DeleteAccountAsync(ValidPassword);

        response.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        (await CountContentAsync(user.User.Id)).users.Should().Be(1);
    }

    [Fact]
    public async Task DeleteAccount_WithoutPassword_ShouldReturn400WithMessageForTheField()
    {
        await LogInAsNewUserAsync();

        var response = await DeleteAccountAsync("");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Should().ContainKey("password");
    }

    [Fact]
    public async Task DeleteAccount_WithoutLogin_ShouldReturn401()
    {
        ClearAuthorizationHeader();

        (await DeleteAccountAsync(ValidPassword)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DeleteAccount_ShouldDeleteImages_AndSucceedEvenIfAFileCannotBeDeleted()
    {
        var user = await LogInAsNewUserAsync();
        await AddRecipeWithOwnIngredientAsync(user.User.Id, "/images/recipes/first.jpg");
        await AddRecipeWithOwnIngredientAsync(user.User.Id, "/images/recipes/second.jpg");
        var brokenImageService = new Mock<IImageService>();
        brokenImageService.Setup(service => service.DeleteImageAsync(It.IsAny<string>()))
            .ThrowsAsync(new IOException("The file is in use"));
        using var brokenFactory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddScoped(_ => brokenImageService.Object)));
        using var client = brokenFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Client.DefaultRequestHeaders.Authorization;

        var response = await client.PostAsJsonAsync(DeletionUrl, new { password = ValidPassword });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        brokenImageService.Verify(service => service.DeleteImageAsync("/images/recipes/first.jpg"), Times.Once);
        brokenImageService.Verify(service => service.DeleteImageAsync("/images/recipes/second.jpg"), Times.Once);
    }

    private Task<HttpResponseMessage> DeleteAccountAsync(string password) =>
        Client.PostAsJsonAsync(DeletionUrl, new { password });

    private Task<HttpResponseMessage> TryLoginAsync(string email) =>
        Client.PostAsJsonAsync("/api/v1/auth/login", new { email, password = ValidPassword });

    private async Task<AuthResponseDto> LogInAsNewUserAsync()
    {
        var userName = $"user{Guid.NewGuid():N}"[..16];
        var user = await RegisterUserAsync(userName, $"{userName}@example.com", ValidPassword);
        SetAuthorizationHeader(user.AccessToken);
        return user;
    }

    private async Task AddRecipeWithOwnIngredientAsync(Guid userId, string? imagePath = null)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var ingredient = new Ingredient { Name = $"Own {Guid.NewGuid()}", Unit = "g", OwnerId = userId };
        context.Recipes.Add(new Recipe
        {
            UserId = userId,
            Title = "Test Recipe",
            ImagePath = imagePath,
            CategoryId = (await context.Categories.FirstAsync()).Id,
            RecipeIngredients = { new RecipeIngredient { Ingredient = ingredient, Quantity = 1 } }
        });
        await context.SaveChangesAsync();
    }

    private async Task<(int users, int recipes, int ingredients)> CountContentAsync(Guid userId)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (
            await context.Users.CountAsync(u => u.Id == userId),
            await context.Recipes.CountAsync(r => r.UserId == userId),
            await context.Ingredients.CountAsync(i => i.OwnerId == userId));
    }

    private async Task<int> CountSharedIngredientsAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await context.Ingredients.CountAsync(i => i.OwnerId == null);
    }
}
