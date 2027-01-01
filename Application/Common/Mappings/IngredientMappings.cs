using Application.DTOs;
using Domain.Entities;

namespace Application.Common.Mappings;

/// <summary>
/// Turns ingredients into the objects that the API sends out
/// </summary>
public static class IngredientMappings
{
    public static IngredientDto ToDto(this Ingredient ingredient) => new()
    {
        Id = ingredient.Id,
        Name = ingredient.Name,
        Unit = ingredient.Unit,
        CreatedAt = ingredient.CreatedAt
    };
}
