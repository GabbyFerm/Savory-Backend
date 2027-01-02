using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Recipes.Commands.UploadRecipeImage;

/// <summary>
/// Validator for UploadRecipeImageCommand
/// </summary>
public class UploadRecipeImageCommandValidator : AbstractValidator<UploadRecipeImageCommand>
{
    public UploadRecipeImageCommandValidator()
    {
        RuleFor(x => x.RecipeId)
            .NotEmpty().WithError(RecipeErrors.IdMissing);

        RuleFor(x => x.FileName)
            .NotEmpty().WithError(RecipeErrors.ImageNameMissing);

        RuleFor(x => x.FileSize)
            .GreaterThan(0).WithError(RecipeErrors.ImageEmpty);
    }
}