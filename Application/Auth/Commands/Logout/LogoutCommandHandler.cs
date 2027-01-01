using Application.Common.Models;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Application.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, OperationResult>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IAuthSessionService _authSessionService;

    public LogoutCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IAuthSessionService authSessionService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _authSessionService = authSessionService;
    }

    public async Task<OperationResult> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        // The access token may have expired, and the user should still be able to log out
        var principal = _jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
        var userId = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var user = userId == null ? null : await _userManager.FindByIdAsync(userId);

        // Only end the session that the refresh token belongs to. If the user has logged in
        // on another device since then, that login keeps working
        if (user?.RefreshToken != null && user.RefreshToken == request.RefreshToken)
        {
            await _authSessionService.EndAsync(user);
        }

        // Unknown tokens also count as logged out, because they can't be used for anything
        return OperationResult.Success();
    }
}
