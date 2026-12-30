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
            .NotEmpty().WithMessage("Recipe ID is required");
    }
}
