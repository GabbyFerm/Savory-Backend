using Application.Common.Models;

namespace Application.Common.Errors;

/// <summary>
/// Errors about recipes, their ingredients and their images
/// </summary>
public static class RecipeErrors
{
    /// <summary>
    /// Also used for someone else's recipe, so nobody can find out that it exists
    /// </summary>
    public static readonly AppError NotFound = new("recipe.notFound", "Recipe not found", ErrorType.NotFound);

    public static readonly AppError IdMissing = new("recipe.idMissing", "Recipe ID is required");

    public static readonly AppError IdsDiffer =
        new("recipe.idsDiffer", "Route ID does not match body ID");

    public static readonly AppError TitleMissing = new("recipe.titleMissing", "Title is required");

    public static readonly AppError TitleTooLong = new("recipe.titleTooLong", "Title must not exceed 200 characters");

    public static AppError DescriptionTooLong(int maxLength) =>
        new("recipe.descriptionTooLong", $"Description must not exceed {maxLength} characters")
        {
            Values = new Dictionary<string, object> { ["maxLength"] = maxLength }
        };

    public static readonly AppError InstructionsMissing =
        new("recipe.instructionsMissing", "Instructions are required");

    public static readonly AppError InstructionsTooLong =
        new("recipe.instructionsTooLong", "Instructions must not exceed 5000 characters");

    public static readonly AppError PrepTimeNegative = new("recipe.prepTimeNegative", "Prep time cannot be negative");

    public static readonly AppError CookTimeNegative = new("recipe.cookTimeNegative", "Cook time cannot be negative");

    public static readonly AppError ServingsTooLow = new("recipe.servingsTooLow", "Servings must be at least 1");

    public static readonly AppError CategoryMissing = new("recipe.categoryMissing", "Category is required");

    // The ingredients in the recipe
    public static readonly AppError IngredientsMissing =
        new("recipe.ingredientsMissing", "At least one ingredient is required");

    public static readonly AppError IngredientRepeated =
        new("recipe.ingredientRepeated", "Each ingredient can only be added once");

    public static readonly AppError IngredientsNotFound =
        new("recipe.ingredientsNotFound", "One or more ingredients were not found");

    public static readonly AppError QuantityNegative = new("recipe.quantityNegative", "Quantity cannot be negative");

    // The image
    public static readonly AppError ImageInvalid =
        new("recipe.imageInvalid", "Invalid image file. Allowed formats: jpg, jpeg, png, webp. Max size: 5MB");

    public static readonly AppError ImageMissing = new("recipe.imageMissing", "No file uploaded");

    public static readonly AppError ImageNameMissing = new("recipe.imageNameMissing", "File name is required");

    public static readonly AppError ImageEmpty = new("recipe.imageEmpty", "File is empty");

    // Searching and sorting the list
    public static readonly AppError SearchTermTooLong =
        new("recipe.searchTermTooLong", "Search term must not exceed 200 characters");

    public static readonly AppError TooManyIngredientNames =
        new("recipe.tooManyIngredientNames", "Cannot search for more than 100 ingredient names");

    public static readonly AppError SortFieldInvalid = new(
        "recipe.sortFieldInvalid",
        "Invalid sort field. Valid options: title, categoryname, createddate, cooktime");

    public static readonly AppError SortOrderInvalid =
        new("recipe.sortOrderInvalid", "Invalid sort order. Valid options: asc, desc");
}
