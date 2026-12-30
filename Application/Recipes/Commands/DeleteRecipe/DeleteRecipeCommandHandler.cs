using Application.Common.Models;
using Application.Interfaces;
using MediatR;

namespace Application.Recipes.Commands.DeleteRecipe;

/// <summary>
/// Handler for deleting a recipe
/// </summary>
public class DeleteRecipeCommandHandler : IRequestHandler<DeleteRecipeCommand, OperationResult>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IImageService _imageService;
    private readonly ICurrentUserService _currentUserService;

    public DeleteRecipeCommandHandler(IRecipeRepository recipeRepository, IImageService imageService, ICurrentUserService currentUserService)
    {
        _recipeRepository = recipeRepository;
        _imageService = imageService;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
    {
        // Get current user ID
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult.Failure("User not authenticated");
        }

        // Load existing recipe
        var recipe = await _recipeRepository.GetByIdAsync(request.Id);
        if (recipe == null)
        {
            return OperationResult.Failure("Recipe not found");
        }

        // Authorization check
        if (recipe.UserId != userId.Value)
        {
            return OperationResult.Failure("You can only delete your own recipes");
        }

        await _recipeRepository.DeleteAsync(request.Id);
        await _recipeRepository.SaveChangesAsync();

        // Delete the image last, so a failed save never leaves a recipe without its image
        if (!string.IsNullOrWhiteSpace(recipe.ImagePath))
        {
            await _imageService.DeleteImageAsync(recipe.ImagePath);
        }

        return OperationResult.Success();
    }
}