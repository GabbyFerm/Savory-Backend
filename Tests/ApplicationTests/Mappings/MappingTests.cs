using Application.Common.Mappings;
using Application.DTOs;
using Domain.Entities;
using FluentAssertions;

namespace Tests.ApplicationTests.Mappings;

/// <summary>
/// Checks that every value is copied from the entity to the DTO
/// </summary>
public class MappingTests
{
    [Fact]
    public void Recipe_ToDto_ShouldCopyEveryValue()
    {
        var flour = new Ingredient { Id = Guid.NewGuid(), Name = "Flour", Unit = "g" };
        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            Title = "Pancakes",
            Description = "Thin ones",
            Instructions = "Mix and fry",
            PrepTime = 10,
            CookTime = 20,
            Servings = 4,
            ImagePath = "/images/recipes/pancakes.jpg",
            CategoryId = Guid.NewGuid(),
            Category = new Category { Name = "Breakfast" },
            CreatedAt = new DateTime(2027, 1, 1),
            UpdatedAt = new DateTime(2027, 1, 2),
            RecipeIngredients = { new RecipeIngredient { IngredientId = flour.Id, Ingredient = flour, Quantity = 2.5m } }
        };

        var dto = recipe.ToDto();

        dto.Should().BeEquivalentTo(new
        {
            recipe.Id,
            Title = "Pancakes",
            Description = "Thin ones",
            Instructions = "Mix and fry",
            PrepTime = 10,
            CookTime = 20,
            Servings = 4,
            ImagePath = "/images/recipes/pancakes.jpg",
            recipe.CategoryId,
            CategoryName = "Breakfast",
            Ingredients = new[]
            {
                new RecipeIngredientDto { IngredientId = flour.Id, IngredientName = "Flour", Quantity = 2.5m, Unit = "g" }
            },
            recipe.CreatedAt,
            recipe.UpdatedAt
        });
        ShouldHaveNoEmptyValues(dto);
    }

    [Fact]
    public void Ingredient_ToDto_ShouldCopyEveryValue()
    {
        var ingredient = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = "Flour",
            Unit = "g",
            CreatedAt = new DateTime(2027, 1, 1)
        };

        var dto = ingredient.ToDto();

        dto.Should().BeEquivalentTo(new { ingredient.Id, Name = "Flour", Unit = "g", ingredient.CreatedAt });
        ShouldHaveNoEmptyValues(dto);
    }

    [Fact]
    public void User_ToDto_ShouldCopyEveryValue()
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "cook",
            Email = "cook@example.com",
            AvatarColor = "#6C5CE7"
        };

        var dto = user.ToDto();

        dto.Should().BeEquivalentTo(new
        {
            user.Id,
            UserName = "cook",
            Email = "cook@example.com",
            AvatarColor = "#6C5CE7"
        });
        ShouldHaveNoEmptyValues(dto);
    }

    /// <summary>
    /// Fails when someone adds a property to a DTO but forgets to copy it in ToDto
    /// </summary>
    private static void ShouldHaveNoEmptyValues<TDto>(TDto dto)
    {
        foreach (var property in typeof(TDto).GetProperties())
        {
            var emptyValue = property.PropertyType.IsValueType ? Activator.CreateInstance(property.PropertyType) : null;
            var value = property.GetValue(dto);

            value.Should().NotBe(emptyValue, "{0} must be copied", property.Name);
            value.Should().NotBe(string.Empty, "{0} must be copied", property.Name);
        }
    }
}
