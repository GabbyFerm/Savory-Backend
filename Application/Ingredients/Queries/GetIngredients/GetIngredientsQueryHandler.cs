using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Ingredients.Queries.GetIngredients;

/// <summary>
/// Handler for getting the shared ingredients and the user's own, with optional search
/// </summary>
public class GetIngredientsQueryHandler : IRequestHandler<GetIngredientsQuery, OperationResult<List<IngredientDto>>>
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetIngredientsQueryHandler(
        IIngredientRepository ingredientRepository,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _ingredientRepository = ingredientRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult<List<IngredientDto>>> Handle(GetIngredientsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult<List<IngredientDto>>.Failure("User not authenticated", ErrorType.Unauthorized);
        }

        // Shared ingredients plus the user's own, or only the user's own
        var ingredients = await _ingredientRepository.ListForUserAsync(userId.Value, request.SearchTerm, request.OnlyOwn);

        var ingredientDtos = _mapper.Map<List<IngredientDto>>(ingredients);

        return OperationResult<List<IngredientDto>>.Success(ingredientDtos);
    }
}