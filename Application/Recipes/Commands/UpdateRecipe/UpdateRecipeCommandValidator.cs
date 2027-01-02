using Application.Common.Errors;
using Application.Common.Extensions;
using Application.Ingredients;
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

        // Title validation
        RuleFor(x => x.Title)
            .NotEmpty().WithError(RecipeErrors.TitleMissing)
            .MaximumLength(200).WithError(RecipeErrors.TitleTooLong);

        // Description validation
        RuleFor(x => x.Description)
            .MaximumLength(1000).WithError(RecipeErrors.DescriptionTooLong(maxLength: 1000));

        // Instructions validation
        RuleFor(x => x.Instructions)
            .NotEmpty().WithError(RecipeErrors.InstructionsMissing);

        // PrepTime validation
        RuleFor(x => x.PrepTime)
            .GreaterThanOrEqualTo(0).WithError(RecipeErrors.PrepTimeNegative);

        // CookTime validation
        RuleFor(x => x.CookTime)
            .GreaterThanOrEqualTo(0).WithError(RecipeErrors.CookTimeNegative);

        // Servings validation
        RuleFor(x => x.Servings)
            .GreaterThan(0).WithError(RecipeErrors.ServingsTooLow);

        // CategoryId validation
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithError(RecipeErrors.CategoryMissing);

        // Ingredients validation
        RuleFor(x => x.Ingredients)
            .NotEmpty().WithError(RecipeErrors.IngredientsMissing)
            .MustNotRepeatIngredients();

        // Validate each ingredient
        RuleForEach(x => x.Ingredients).ChildRules(ingredient =>
        {
            ingredient.RuleFor(x => x.IngredientId)
                .NotEmpty().WithError(IngredientErrors.IdMissing);

            // Allow zero quantity for "to taste" ingredients
            ingredient.RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0).WithError(RecipeErrors.QuantityNegative);

            // No unit at all is fine, then the ingredient's usual unit is used
            ingredient.RuleFor(x => x.Unit)
                .Must(unit => unit == null || IngredientUnits.IsValid(unit))
                .WithError(IngredientErrors.UnitInvalid);
        });
    }
}