using Application.DTOs;
using Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Tests.InfrastructureTests;

/// <summary>
/// Checks account lockout, and that refresh tokens stop working after logout and password change
/// </summary>
public class AuthProtectionTests : IntegrationTestBase
{
    private const string Password = "Test123";
    private const string WrongPassword = "Wrong123";
    private const int MaxFailedAttempts = 5;
    private readonly CustomWebApplicationFactory _factory;

    public AuthProtectionTests(CustomWebApplicationFactory factory) : base(factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_AfterTooManyWrongPasswords_ShouldBeLockedEvenWithTheRightPassword()
    {
        var user = await RegisterUniqueUserAsync();

        for (var attempt = 1; attempt < MaxFailedAttempts; attempt++)
        {
            (await TryLoginAsync(user, WrongPassword)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        (await TryLoginAsync(user, WrongPassword)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);

        var response = await TryLoginAsync(user, Password);
        response.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Detail.Should().StartWith("Too many failed login attempts");
    }

    [Fact]
    public async Task Login_WhenTheLockoutHasEnded_ShouldWork()
    {
        var user = await RegisterUniqueUserAsync();
        for (var attempt = 1; attempt <= MaxFailedAttempts; attempt++)
        {
            await TryLoginAsync(user, WrongPassword);
        }

        // Moves the end of the lockout to the past, instead of waiting for it
        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var savedUser = await userManager.FindByEmailAsync(user.User.Email);
            await userManager.SetLockoutEndDateAsync(savedUser!, DateTimeOffset.UtcNow.AddMinutes(-1));
        }

        (await TryLoginAsync(user, Password)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Login_WithRightPassword_ShouldResetTheCounter()
    {
        var user = await RegisterUniqueUserAsync();

        for (var round = 1; round <= 2; round++)
        {
            for (var attempt = 1; attempt < MaxFailedAttempts; attempt++)
            {
                await TryLoginAsync(user, WrongPassword);
            }

            (await TryLoginAsync(user, Password)).StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }

    [Fact]
    public async Task Refresh_AfterLogout_ShouldReturn401()
    {
        var user = await RegisterUniqueUserAsync();

        (await LogoutAsync(user)).StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await RefreshAsync(user)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await RefreshAsync(user, refreshToken: "")).IsSuccessStatusCode.Should().BeFalse();
    }

    [Fact]
    public async Task Logout_WithAnOldRefreshToken_ShouldNotEndTheNewLogin()
    {
        var oldLogin = await RegisterUniqueUserAsync();
        var newLogin = await LoginUserAsync(oldLogin.User.Email, Password);

        (await LogoutAsync(oldLogin)).StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await RefreshAsync(newLogin)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Logout_WithUnknownTokens_ShouldStillReturn204()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/logout",
            new { accessToken = "not-a-token", refreshToken = "not-a-token" });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task ChangePassword_ShouldReplaceTheRefreshToken()
    {
        const string newPassword = "NewTest123";
        var oldLogin = await RegisterUniqueUserAsync();
        SetAuthorizationHeader(oldLogin.AccessToken);

        var response = await Client.PutAsJsonAsync("/api/v1/profile/password",
            new { currentPassword = Password, newPassword, confirmPassword = newPassword });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var newLogin = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        (await RefreshAsync(oldLogin)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await RefreshAsync(newLogin!)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private Task<AuthResponseDto> RegisterUniqueUserAsync()
    {
        var userName = $"user{Guid.NewGuid():N}"[..16];
        return RegisterUserAsync(userName, $"{userName}@example.com", Password);
    }

    private Task<HttpResponseMessage> TryLoginAsync(AuthResponseDto user, string password) =>
        Client.PostAsJsonAsync("/api/v1/auth/login", new { email = user.User.Email, password });

    private Task<HttpResponseMessage> LogoutAsync(AuthResponseDto login) =>
        Client.PostAsJsonAsync("/api/v1/auth/logout",
            new { accessToken = login.AccessToken, refreshToken = login.RefreshToken });

    private Task<HttpResponseMessage> RefreshAsync(AuthResponseDto login, string? refreshToken = null) =>
        Client.PostAsJsonAsync("/api/v1/auth/refresh",
            new { accessToken = login.AccessToken, refreshToken = refreshToken ?? login.RefreshToken });
}
