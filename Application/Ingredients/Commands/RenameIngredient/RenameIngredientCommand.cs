using Application.Common.Models;
using Application.DTOs;
using MediatR;

namespace Application.Ingredients.Commands.RenameIngredient;

/// <summary>
/// Command to give one of the user's own ingredients a new name.
/// The unit can't be changed, because that would change the meaning of the quantities in recipes
/// </summary>
public class RenameIngredientCommand : IRequest<OperationResult<IngredientDto>>
{
    /// <summary>
    /// Ingredient ID. The controller takes it from the address
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The new name
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
