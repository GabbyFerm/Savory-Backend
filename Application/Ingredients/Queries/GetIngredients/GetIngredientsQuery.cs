using Application.Common.Models;
using Application.DTOs;
using MediatR;

namespace Application.Ingredients.Queries.GetIngredients;

/// <summary>
/// Query to get the shared ingredients and the user's own, with optional search
/// </summary>
public class GetIngredientsQuery : IRequest<OperationResult<List<IngredientDto>>>
{
    /// <summary>
    /// Optional search term to filter ingredients by name
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// True to leave out the shared ingredients
    /// </summary>
    public bool OnlyOwn { get; set; }
}