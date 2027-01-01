using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, OperationResult<AuthResponseDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IAuthSessionService _authSessionService;

    public LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IAuthSessionService authSessionService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _authSessionService = authSessionService;
    }

    public async Task<OperationResult<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find user by email
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return OperationResult<AuthResponseDto>.Failure("Invalid email or password", ErrorType.Unauthorized);
        }

        // Verify password. Wrong passwords are counted, and too many of them lock the account for a while
        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            return OperationResult<AuthResponseDto>.Failure(
                "Too many failed login attempts. Please try again in a few minutes.",
                ErrorType.TooManyRequests);
        }

        if (!result.Succeeded)
        {
            return OperationResult<AuthResponseDto>.Failure("Invalid email or password", ErrorType.Unauthorized);
        }

        return OperationResult<AuthResponseDto>.Success(await _authSessionService.StartAsync(user));
    }
}
