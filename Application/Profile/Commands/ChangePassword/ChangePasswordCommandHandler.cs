using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Profile.Commands.ChangePassword;

/// <summary>
/// Handler for changing user password
/// </summary>
public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, OperationResult<AuthResponseDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuthSessionService _authSessionService;

    public ChangePasswordCommandHandler(
        UserManager<ApplicationUser> userManager,
        ICurrentUserService currentUserService,
        IAuthSessionService authSessionService)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
        _authSessionService = authSessionService;
    }

    public async Task<OperationResult<AuthResponseDto>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        // Get current user ID
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult<AuthResponseDto>.Failure("User not authenticated", ErrorType.Unauthorized);
        }

        // Get user from database
        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null)
        {
            return OperationResult<AuthResponseDto>.Failure("User not found", ErrorType.Unauthorized);
        }

        // Change password
        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword);

        if (!result.Succeeded)
        {
            return OperationResult<AuthResponseDto>.Failure(
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        // Replaces the refresh token, so someone who has the old one is logged out.
        // The user who changed the password gets the new one and stays logged in
        return OperationResult<AuthResponseDto>.Success(await _authSessionService.StartAsync(user));
    }
}