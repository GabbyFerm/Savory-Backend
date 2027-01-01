using FluentValidation;

namespace Application.Ingredients.Commands.RenameIngredient;

/// <summary>
/// Validator for RenameIngredientCommand
/// </summary>
public class RenameIngredientCommandValidator : AbstractValidator<RenameIngredientCommand>
{
    public RenameIngredientCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Ingredient ID is required");

        RuleFor(x => x.Name).MustBeIngredientName();
    }
}
