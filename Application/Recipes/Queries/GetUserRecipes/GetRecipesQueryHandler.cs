using Application.Common.Errors;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Recipes.Queries.GetUserRecipes;

/// <summary>
/// Handler for getting all users recipes
/// </summary>
public class GetRecipesQueryHandler : IRequestHandler<GetRecipesQuery, OperationResult<PagedResult<RecipeDto>>>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetRecipesQueryHandler(IRecipeRepository recipeRepository, ICurrentUserService currentUserService)
    {
        _recipeRepository = recipeRepository;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult<PagedResult<RecipeDto>>> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        if (userId == null)
        {
            return OperationResult<PagedResult<RecipeDto>>.Failure(UserErrors.NotAuthenticated);
        }

        // Apply defaults if not provided
        var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 10;

        var (recipes, totalCount) = await _recipeRepository.GetUserRecipesAsync(
            userId.Value,
            request.SearchTerm,
            request.CategoryId,
            request.SortBy,
            request.SortOrder,
            request.IngredientName,
            pageNumber,
            pageSize,
            request.TranslatedIngredientNames);

        var recipeDtos = recipes.Select(recipe => recipe.ToDto()).ToList();

        var pagedResult = new PagedResult<RecipeDto>
        {
            Items = recipeDtos,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return OperationResult<PagedResult<RecipeDto>>.Success(pagedResult);
    }
}