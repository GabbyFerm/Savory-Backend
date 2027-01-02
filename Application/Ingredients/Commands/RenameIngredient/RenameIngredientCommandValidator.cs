using Application.Common.Errors;
using Application.Common.Extensions;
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
            .NotEmpty().WithError(IngredientErrors.IdMissing);

        RuleFor(x => x.Name).MustBeIngredientName();
    }
}
