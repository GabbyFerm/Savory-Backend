using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Ingredients.Commands.CreateIngredient;

/// <summary>
/// Handler for creating a new private ingredient
/// </summary>
public class CreateIngredientCommandHandler : IRequestHandler<CreateIngredientCommand, OperationResult<IngredientDto>>
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateIngredientCommandHandler(
        IIngredientRepository ingredientRepository,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _ingredientRepository = ingredientRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult<IngredientDto>> Handle(CreateIngredientCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult<IngredientDto>.Failure("User not authenticated", ErrorType.Unauthorized);
        }

        // The name must be new among the shared ingredients and the user's own.
        // Another user's private ingredient with the same name does not matter.
        var existingIngredient = await _ingredientRepository.GetByNameForUserAsync(request.Name, userId.Value);
        if (existingIngredient != null)
        {
            return OperationResult<IngredientDto>.Failure($"Ingredient '{request.Name}' already exists", ErrorType.Conflict);
        }

        // Create a private ingredient that only this user can see
        var ingredient = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Unit = request.Unit,
            OwnerId = userId.Value,
            CreatedAt = DateTime.UtcNow,
        };

        await _ingredientRepository.AddAsync(ingredient);
        await _ingredientRepository.SaveChangesAsync();

        var ingredientDto = _mapper.Map<IngredientDto>(ingredient);

        return OperationResult<IngredientDto>.Success(ingredientDto);
    }
}