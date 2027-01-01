using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// Starts and ends the time a user is logged in
/// </summary>
public interface IAuthSessionService
{
    /// <summary>
    /// Creates new tokens for the user. The user's earlier refresh token stops working
    /// </summary>
    Task<AuthResponseDto> StartAsync(ApplicationUser user);

    /// <summary>
    /// Removes the user's refresh token, so it can't be used to get new access tokens
    /// </summary>
    Task EndAsync(ApplicationUser user);
}
