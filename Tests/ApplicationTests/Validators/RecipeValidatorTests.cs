using Application.DTOs;
using Application.Recipes.Commands.CreateRecipe;
using Application.Recipes.Commands.UpdateRecipe;
using FluentAssertions;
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

    [Theory]
    [InlineData(null, true)] // The ingredient's usual unit
    [InlineData("as needed", true)]
    [InlineData("Tsp", true)]
    [InlineData("", false)]
    [InlineData("buckets", false)]
    public void CreateAndUpdate_ShouldOnlyAcceptKnownUnits(string? unit, bool isValid)
    {
        List<RecipeIngredientCreateDto> ingredients = [new() { IngredientId = Guid.NewGuid(), Unit = unit }];

        var createResult = new CreateRecipeCommandValidator()
            .TestValidate(new CreateRecipeCommand { Ingredients = ingredients });
        var updateResult = new UpdateRecipeCommandValidator()
            .TestValidate(new UpdateRecipeCommand { Ingredients = ingredients });

        createResult.Errors.Any(e => e.PropertyName.EndsWith("Unit")).Should().Be(!isValid);
        updateResult.Errors.Any(e => e.PropertyName.EndsWith("Unit")).Should().Be(!isValid);
    }

    [Theory]
    [InlineData(1000, 5000, true)]
    [InlineData(1001, 5001, false)]
    public void CreateAndUpdate_ShouldHaveTheSameLimits(int descriptionLength, int instructionsLength, bool isValid)
    {
        var description = new string('a', descriptionLength);
        var instructions = new string('a', instructionsLength);

        var createResult = new CreateRecipeCommandValidator()
            .TestValidate(new CreateRecipeCommand { Description = description, Instructions = instructions });
        var updateResult = new UpdateRecipeCommandValidator()
            .TestValidate(new UpdateRecipeCommand { Description = description, Instructions = instructions });

        foreach (var fieldName in new[] { "Description", "Instructions" })
        {
            createResult.Errors.Any(e => e.PropertyName == fieldName).Should().Be(!isValid);
            updateResult.Errors.Any(e => e.PropertyName == fieldName).Should().Be(!isValid);
        }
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
