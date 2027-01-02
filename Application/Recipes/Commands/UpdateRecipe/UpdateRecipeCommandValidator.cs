using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Recipes.Commands.UpdateRecipe;

/// <summary>
/// Validator for UpdateRecipeCommand
/// </summary>
public class UpdateRecipeCommandValidator : AbstractValidator<UpdateRecipeCommand>
{
    public UpdateRecipeCommandValidator()
    {
        // Id validation
        RuleFor(x => x.Id)
            .NotEmpty().WithError(RecipeErrors.IdMissing);

        Include(new RecipeFieldsValidator());
    }
}
