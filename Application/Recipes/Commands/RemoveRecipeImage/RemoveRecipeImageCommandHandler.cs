using Application.Common.Models;
using Application.Interfaces;
using MediatR;

namespace Application.Recipes.Commands.RemoveRecipeImage;

/// <summary>
/// Handler for removing the image from a recipe
/// </summary>
public class RemoveRecipeImageCommandHandler : IRequestHandler<RemoveRecipeImageCommand, OperationResult>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IImageService _imageService;
    private readonly ICurrentUserService _currentUserService;

    public RemoveRecipeImageCommandHandler(IRecipeRepository recipeRepository, IImageService imageService, ICurrentUserService currentUserService)
    {
        _recipeRepository = recipeRepository;
        _imageService = imageService;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult> Handle(RemoveRecipeImageCommand request, CancellationToken cancellationToken)
    {
        // Get current user ID
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult.Failure("User not authenticated", ErrorType.Unauthorized);
        }

        // Same answer for a missing recipe and someone else's, so nobody can find out which ids exist
        var recipe = await _recipeRepository.GetByIdAsync(request.RecipeId);
        if (recipe == null || recipe.UserId != userId.Value)
        {
            return OperationResult.Failure("Recipe not found", ErrorType.NotFound);
        }

        // Nothing to remove, so the recipe is already in the state the user asked for
        if (string.IsNullOrWhiteSpace(recipe.ImagePath))
        {
            return OperationResult.Success();
        }

        var oldImagePath = recipe.ImagePath;

        recipe.ImagePath = null;
        recipe.UpdatedAt = DateTime.UtcNow;

        await _recipeRepository.UpdateAsync(recipe);
        await _recipeRepository.SaveChangesAsync();

        // Delete the file last, so a failed save never leaves a recipe pointing at a missing image
        await _imageService.DeleteImageAsync(oldImagePath);

        return OperationResult.Success();
    }
}
