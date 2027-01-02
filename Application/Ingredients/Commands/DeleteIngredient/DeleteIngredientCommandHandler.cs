using Application.Common.Errors;
using Application.Common.Models;
using Application.Interfaces;
using MediatR;

namespace Application.Ingredients.Commands.DeleteIngredient;

/// <summary>
/// Handler for removing one of the user's own ingredients
/// </summary>
public class DeleteIngredientCommandHandler : IRequestHandler<DeleteIngredientCommand, OperationResult>
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteIngredientCommandHandler(
        IIngredientRepository ingredientRepository,
        ICurrentUserService currentUserService)
    {
        _ingredientRepository = ingredientRepository;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult> Handle(DeleteIngredientCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult.Failure(UserErrors.NotAuthenticated);
        }

        // Someone else's ingredient gives the same answer as one that does not exist
        var ingredient = await _ingredientRepository.GetByIdForUserAsync(request.Id, userId.Value);
        if (ingredient == null)
        {
            return OperationResult.Failure(IngredientErrors.NotFound);
        }

        if (ingredient.IsShared)
        {
            return OperationResult.Failure(IngredientErrors.SharedCannotBeRemoved);
        }

        // The database would also remove the ingredient from every recipe without a warning, so stop here
        var recipeCount = await _ingredientRepository.CountRecipesWithIngredientAsync(ingredient.Id);
        if (recipeCount > 0)
        {
            return OperationResult.Failure(IngredientErrors.UsedInRecipes(ingredient.Name, recipeCount));
        }

        await _ingredientRepository.DeleteAsync(ingredient.Id);
        await _ingredientRepository.SaveChangesAsync();

        return OperationResult.Success();
    }
}
