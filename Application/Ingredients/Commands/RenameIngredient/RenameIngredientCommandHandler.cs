using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Ingredients.Commands.RenameIngredient;

/// <summary>
/// Handler for renaming one of the user's own ingredients
/// </summary>
public class RenameIngredientCommandHandler : IRequestHandler<RenameIngredientCommand, OperationResult<IngredientDto>>
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public RenameIngredientCommandHandler(
        IIngredientRepository ingredientRepository,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _ingredientRepository = ingredientRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult<IngredientDto>> Handle(RenameIngredientCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult<IngredientDto>.Failure("User not authenticated", ErrorType.Unauthorized);
        }

        // Someone else's ingredient gives the same answer as one that does not exist
        var ingredient = await _ingredientRepository.GetByIdForUserAsync(request.Id, userId.Value);
        if (ingredient == null)
        {
            return OperationResult<IngredientDto>.Failure("Ingredient not found", ErrorType.NotFound);
        }

        if (ingredient.IsShared)
        {
            return OperationResult<IngredientDto>.Failure("Shared ingredients can't be changed", ErrorType.Forbidden);
        }

        // The ingredient may keep its own name, for example to change "tofu" to "Tofu"
        var newName = request.Name.Trim();
        var ingredientWithSameName = await _ingredientRepository.GetByNameForUserAsync(newName, userId.Value);
        if (ingredientWithSameName != null && ingredientWithSameName.Id != ingredient.Id)
        {
            return OperationResult<IngredientDto>.Failure($"Ingredient '{newName}' already exists", ErrorType.Conflict);
        }

        // Recipes store the ingredient's id, so they all show the new name
        ingredient.Name = newName;
        ingredient.UpdatedAt = DateTime.UtcNow;

        await _ingredientRepository.SaveChangesAsync();

        return OperationResult<IngredientDto>.Success(_mapper.Map<IngredientDto>(ingredient));
    }
}
