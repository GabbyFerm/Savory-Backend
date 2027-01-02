using FluentValidation;

namespace Application.Recipes.Commands.CreateRecipe;

/// <summary>
/// Validator for CreateRecipeCommand
/// </summary>
public class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    public CreateRecipeCommandValidator()
    {
        Include(new RecipeFieldsValidator());
    }
}
