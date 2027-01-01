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
            .Must(BeValidUnit).WithMessage("Unit must be one of: g, kg, ml, l, pcs, tbsp, tsp, cup, dl, pinch, to taste");
    }

    private bool BeValidUnit(string unit)
    {
        var validUnits = new[] { "g", "kg", "ml", "l", "pcs", "tbsp", "tsp", "cup", "oz", "lb", "dl", "pinch", "to taste" };
        return validUnits.Contains(unit.ToLower());
    }
}