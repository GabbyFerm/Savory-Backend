using Application.Common.Models;
using MediatR;

namespace Application.Recipes.Commands.RemoveRecipeImage;

/// <summary>
/// Command to remove the image from a recipe
/// </summary>
public class RemoveRecipeImageCommand : IRequest<OperationResult>
{
    public Guid RecipeId { get; set; }
}
