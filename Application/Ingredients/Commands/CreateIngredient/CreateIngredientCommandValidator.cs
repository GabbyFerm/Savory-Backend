using Application.Common.Errors;
using Application.Common.Extensions;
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
            .NotEmpty().WithError(IngredientErrors.UnitMissing)
            .MaximumLength(20).WithError(IngredientErrors.UnitTooLong)
            .Must(IngredientUnits.IsValid).WithError(IngredientErrors.UnitInvalid);
    }
}
