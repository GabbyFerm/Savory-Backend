using FluentValidation;

namespace Application.Ingredients.Commands.DeleteIngredient;

/// <summary>
/// Validator for DeleteIngredientCommand
/// </summary>
public class DeleteIngredientCommandValidator : AbstractValidator<DeleteIngredientCommand>
{
    public DeleteIngredientCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Ingredient ID is required");
    }
}
