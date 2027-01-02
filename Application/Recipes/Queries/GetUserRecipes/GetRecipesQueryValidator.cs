using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Recipes.Queries.GetUserRecipes;

/// <summary>
/// Validator for GetRecipesQuery
/// </summary>
public class GetRecipesQueryValidator : AbstractValidator<GetRecipesQuery>
{
    public GetRecipesQueryValidator()
    {
        // PageNumber validation
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithError(GeneralErrors.PageNumberTooLow);

        // PageSize validation
        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithError(GeneralErrors.PageSizeTooLow)
            .LessThanOrEqualTo(100).WithError(GeneralErrors.PageSizeTooHigh);

        // SearchTerm validation (optional)
        RuleFor(x => x.SearchTerm)
            .MaximumLength(200).WithError(RecipeErrors.SearchTermTooLong)
            .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm));

        // IngredientName validation (optional)
        RuleFor(x => x.IngredientName)
            .MaximumLength(100).WithError(IngredientErrors.NameTooLong)
            .When(x => !string.IsNullOrWhiteSpace(x.IngredientName));

        // TranslatedIngredientNames validation. A limit, so that nobody can make the search very slow
        RuleFor(x => x.TranslatedIngredientNames)
            .Must(names => names.Length <= 100).WithError(RecipeErrors.TooManyIngredientNames);

        // SortBy validation (optional)
        RuleFor(x => x.SortBy)
            .Must(BeValidSortField).WithError(RecipeErrors.SortFieldInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy));

        // SortOrder validation (optional)
        RuleFor(x => x.SortOrder)
            .Must(BeValidSortOrder).WithError(RecipeErrors.SortOrderInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.SortOrder));
    }

    private bool BeValidSortField(string? sortBy)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            return true;

        var validFields = new[] { "title", "categoryname", "createddate", "cooktime" };
        return validFields.Contains(sortBy.ToLower());
    }

    private bool BeValidSortOrder(string? sortOrder)
    {
        if (string.IsNullOrWhiteSpace(sortOrder))
            return true;

        var validOrders = new[] { "asc", "desc" };
        return validOrders.Contains(sortOrder.ToLower());
    }
}