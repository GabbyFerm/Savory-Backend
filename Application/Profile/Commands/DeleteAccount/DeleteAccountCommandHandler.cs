using Application.Common.Models;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Profile.Commands.DeleteAccount;

/// <summary>
/// Handler for deleting the current user's account
/// </summary>
public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand, OperationResult<bool>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IImageService _imageService;
    private readonly ILogger<DeleteAccountCommandHandler> _logger;

    public DeleteAccountCommandHandler(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICurrentUserService currentUserService,
        IAccountRepository accountRepository,
        IImageService imageService,
        ILogger<DeleteAccountCommandHandler> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _currentUserService = currentUserService;
        _accountRepository = accountRepository;
        _imageService = imageService;
        _logger = logger;
    }

    public async Task<OperationResult<bool>> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        // Get current user ID
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult<bool>.Failure("User not authenticated", ErrorType.Unauthorized);
        }

        // Get user from database
        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null)
        {
            return OperationResult<bool>.Failure("User not found", ErrorType.Unauthorized);
        }

        // Wrong passwords are counted in the same way as when you log in
        var passwordCheck = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (passwordCheck.IsLockedOut)
        {
            return OperationResult<bool>.Failure(
                "Too many wrong passwords. Please try again in a few minutes.",
                ErrorType.TooManyRequests);
        }

        if (!passwordCheck.Succeeded)
        {
            return OperationResult<bool>.Failure("Incorrect password");
        }

        var imagePaths = await _accountRepository.DeleteWithContentAsync(user);

        // The files go last. If the database had failed, the recipes would still need their images
        await DeleteImagesAsync(imagePaths);

        return OperationResult<bool>.Success(true);
    }

    private async Task DeleteImagesAsync(IEnumerable<string> imagePaths)
    {
        foreach (var imagePath in imagePaths)
        {
            try
            {
                await _imageService.DeleteImageAsync(imagePath);
            }
            catch (Exception exception)
            {
                // The account is already gone, so one leftover file must not look like a failed delete
                _logger.LogError(exception, "Could not delete the image {ImagePath} of a deleted account", imagePath);
            }
        }
    }
}
