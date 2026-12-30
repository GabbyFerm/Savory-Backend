using Application.DTOs;
using Application.Recipes.Commands.CreateRecipe;
using Application.Recipes.Commands.UpdateRecipe;
using FluentValidation.TestHelper;

namespace Tests.ApplicationTests.Validators;

public class RecipeValidatorTests
{
    [Fact]
    public void Create_SameIngredientTwice_ShouldHaveError()
    {
        var command = new CreateRecipeCommand { Ingredients = SameIngredientTwice() };

        var result = new CreateRecipeCommandValidator().TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Ingredients)
            .WithErrorMessage("Each ingredient can only be added once");
    }

    [Fact]
    public void Update_SameIngredientTwice_ShouldHaveError()
    {
        var command = new UpdateRecipeCommand { Ingredients = SameIngredientTwice() };

        var result = new UpdateRecipeCommandValidator().TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Ingredients)
            .WithErrorMessage("Each ingredient can only be added once");
    }

    [Fact]
    public void Update_ZeroCookTime_ShouldBeAllowed()
    {
        // A salad has no cook time
        var command = new UpdateRecipeCommand { CookTime = 0 };

        var result = new UpdateRecipeCommandValidator().TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.CookTime);
    }

    private static List<RecipeIngredientCreateDto> SameIngredientTwice()
    {
        var ingredientId = Guid.NewGuid();

        return
        [
            new RecipeIngredientCreateDto { IngredientId = ingredientId, Quantity = 1 },
            new RecipeIngredientCreateDto { IngredientId = ingredientId, Quantity = 2 }
        ];
    }
}
