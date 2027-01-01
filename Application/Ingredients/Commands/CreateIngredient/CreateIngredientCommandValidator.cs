using FluentValidation;

namespace Application.Ingredients.Commands.CreateIngredient;

/// <summary>
/// Validator for CreateIngredientCommand
/// </summary>
public class CreateIngredientCommandValidator : AbstractValidator<CreateIngredientCommand>
{
    public CreateIngredientCommandValidator()
    {
        // Name validation
        RuleFor(x => x.Name).MustBeIngredientName();

        // Unit validation
        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Unit is required")
            .MaximumLength(20).WithMessage("Unit must not exceed 20 characters")
            .Must(IngredientUnits.IsValid).WithMessage(IngredientUnits.ErrorMessage);
    }
}
