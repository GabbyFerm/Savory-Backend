using Application.Common.Models;
using MediatR;

namespace Application.Ingredients.Commands.DeleteIngredient;

/// <summary>
/// Command to remove one of the user's own ingredients
/// </summary>
public class DeleteIngredientCommand : IRequest<OperationResult>
{
    /// <summary>
    /// Ingredient ID
    /// </summary>
    public Guid Id { get; set; }
}
