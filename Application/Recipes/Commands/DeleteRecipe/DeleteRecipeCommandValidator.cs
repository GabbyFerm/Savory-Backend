using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Recipes.Commands.DeleteRecipe;

/// <summary>
/// Validator for DeleteRecipeCommand
/// </summary>
public class DeleteRecipeCommandValidator : AbstractValidator<DeleteRecipeCommand>
{
    public DeleteRecipeCommandValidator()
    {
        // Id validation
        RuleFor(x => x.Id)
            .NotEmpty().WithError(RecipeErrors.IdMissing);
    }
}