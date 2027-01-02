using Application.Common.Errors;
using Application.Common.Models;
using Application.DTOs;
using Application.Recipes.Commands.CreateRecipe;
using Application.Recipes.Commands.UpdateRecipe;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Validators;
using System.Reflection;

namespace Tests.ApplicationTests.Errors;

/// <summary>
/// Checks that no error is forgotten or mixed up with another one
/// </summary>
public class ErrorCodeTests
{
    private static readonly Assembly ApplicationAssembly = typeof(AppError).Assembly;

    [Fact]
    public void Codes_ShouldBeUnique()
    {
        var codes = new[] { typeof(GeneralErrors), typeof(UserErrors), typeof(RecipeErrors), typeof(IngredientErrors) }
            .SelectMany(errorClass => errorClass.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Select(field => ((AppError)field.GetValue(null)!).Code);

        codes.Should().NotBeEmpty().And.OnlyHaveUniqueItems();
    }

    [Fact]
    public void ValidationRules_ShouldAllHaveACodeOfOurOwn()
    {
        var validators = ApplicationAssembly.GetTypes()
            .Where(type => typeof(IValidator).IsAssignableFrom(type) && !type.IsAbstract)
            .Select(type => (IValidator)Activator.CreateInstance(type)!);

        // A rule with only WithMessage gets a standard code, such as "NotEmptyValidator"
        var codes = validators.SelectMany(GetErrorCodes).ToList();

        codes.Should().NotBeEmpty().And.OnlyContain(code => code.Contains('.'));
    }

    [Fact]
    public void RulesForEachIngredient_ShouldHaveACodeOfOurOwn()
    {
        List<RecipeIngredientCreateDto> ingredients = [new() { Quantity = -1, Unit = "buckets" }];

        var createResult = new CreateRecipeCommandValidator().Validate(new CreateRecipeCommand { Ingredients = ingredients });
        var updateResult = new UpdateRecipeCommandValidator().Validate(new UpdateRecipeCommand { Ingredients = ingredients });

        string[] expectedCodes = ["ingredient.idMissing", "recipe.quantityNegative", "ingredient.unitInvalid"];
        createResult.Errors.Select(error => error.ErrorCode).Should().Contain(expectedCodes);
        updateResult.Errors.Select(error => error.ErrorCode).Should().Contain(expectedCodes);
    }

    /// <summary>
    /// The codes of all rules, except the rules inside a list. Those are checked in the test below
    /// </summary>
    private static IEnumerable<string> GetErrorCodes(IValidator validator)
    {
        foreach (var component in validator.CreateDescriptor().Rules.SelectMany(rule => rule.Components))
        {
            if (component.Validator is IChildValidatorAdaptor)
            {
                continue;
            }

            yield return component.ErrorCode;
        }
    }
}
