using Application.Common.Errors;
using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, OperationResult<AuthResponseDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IAuthSessionService _authSessionService;

    public RefreshTokenCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IAuthSessionService authSessionService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _authSessionService = authSessionService;
    }

    public async Task<OperationResult<AuthResponseDto>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        // Validate access token (without checking expiry)
        var principal = _jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
        if (principal == null)
        {
            return OperationResult<AuthResponseDto>.Failure(UserErrors.InvalidAccessToken);
        }

        var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return OperationResult<AuthResponseDto>.Failure(UserErrors.InvalidTokenClaims);
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return OperationResult<AuthResponseDto>.Failure(UserErrors.NotFound);
        }

        // Validate refresh token. The user has none after logging out
        if (string.IsNullOrEmpty(user.RefreshToken) || user.RefreshToken != request.RefreshToken)
        {
            return OperationResult<AuthResponseDto>.Failure(UserErrors.InvalidRefreshToken);
        }

        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return OperationResult<AuthResponseDto>.Failure(UserErrors.RefreshTokenExpired);
        }

        // Replaces the used refresh token with a new one
        return OperationResult<AuthResponseDto>.Success(await _authSessionService.StartAsync(user));
    }
}
