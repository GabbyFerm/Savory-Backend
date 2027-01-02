using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Recipes.Commands.RemoveRecipeImage;

/// <summary>
/// Validator for RemoveRecipeImageCommand
/// </summary>
public class RemoveRecipeImageCommandValidator : AbstractValidator<RemoveRecipeImageCommand>
{
    public RemoveRecipeImageCommandValidator()
    {
        RuleFor(x => x.RecipeId)
            .NotEmpty().WithError(RecipeErrors.IdMissing);
    }
}
