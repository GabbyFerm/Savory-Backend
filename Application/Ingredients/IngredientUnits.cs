namespace Application.Ingredients;

/// <summary>
/// The units that the API accepts, for ingredients and for recipe rows
/// </summary>
public static class IngredientUnits
{
    /// <summary>
    /// Units that say enough on their own, such as salt "to taste"
    /// </summary>
    private static readonly string[] WithoutQuantity = ["to taste", "as needed"];

    private static readonly string[] All =
    [
        "g", "kg", "ml", "dl", "l", "tsp", "tbsp", "cup", "oz", "lb", "pcs", "cloves", "pinch",
        .. WithoutQuantity
    ];

    public static readonly string ErrorMessage = $"Unit must be one of: {string.Join(", ", All)}";

    public static bool IsValid(string unit) => All.Contains(unit.ToLowerInvariant());

    public static bool HasNoQuantity(string? unit) => WithoutQuantity.Contains(unit?.ToLowerInvariant());
}
