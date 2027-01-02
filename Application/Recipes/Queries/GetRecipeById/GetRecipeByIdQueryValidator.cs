using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Recipes.Queries.GetRecipeById;

/// <summary>
/// Validator for GetRecipeByIdQuery
/// </summary>
public class GetRecipeByIdQueryValidator : AbstractValidator<GetRecipeByIdQuery>
{
    public GetRecipeByIdQueryValidator()
    {
        // Id validation
        RuleFor(x => x.Id)
            .NotEmpty().WithError(RecipeErrors.IdMissing);
    }
}