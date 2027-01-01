using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Ingredients.Queries.GetIngredientById;

/// <summary>
/// Handler for getting a single ingredient by ID
/// </summary>
public class GetIngredientByIdQueryHandler : IRequestHandler<GetIngredientByIdQuery, OperationResult<IngredientDto>>
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetIngredientByIdQueryHandler(
        IIngredientRepository ingredientRepository,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _ingredientRepository = ingredientRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult<IngredientDto>> Handle(GetIngredientByIdQuery request, CancellationToken cancellationToken)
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

        var ingredientDto = _mapper.Map<IngredientDto>(ingredient);

        return OperationResult<IngredientDto>.Success(ingredientDto);
    }
}