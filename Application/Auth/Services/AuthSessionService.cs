using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Services;

/// <summary>
/// Creates and removes the tokens that keep a user logged in.
/// Login, register, refresh and password change all use this, so they work the same way
/// </summary>
public class AuthSessionService : IAuthSessionService
{
    private const int RefreshTokenLifetimeInDays = 7;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IMapper _mapper;

    public AuthSessionService(UserManager<ApplicationUser> userManager, IJwtService jwtService, IMapper mapper)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> StartAsync(ApplicationUser user)
    {
        var accessToken = _jwtService.GenerateToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // A user has one refresh token, so saving the new one replaces the old one
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(RefreshTokenLifetimeInDays);
        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = _mapper.Map<UserProfileDto>(user)
        };
    }

    public async Task EndAsync(ApplicationUser user)
    {
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);
    }
}
