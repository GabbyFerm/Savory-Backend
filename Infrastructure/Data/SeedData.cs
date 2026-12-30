using Domain.Entities;

namespace Infrastructure.Data;

/// <summary>
/// The categories and ingredients that every new database starts with.
/// </summary>
/// <remarks>
/// EF Core compares these rows with the last migration, so every value must stay the same.
/// Never use Guid.NewGuid() or DateTime.UtcNow here. EF Core would see new rows every time
/// and try to delete and re-create them in the next migration.
/// </remarks>
public static class SeedData
{
    // The time the InitialCreate migration was made
    private static readonly DateTime InitialCreateTime =
        new(2025, 12, 5, 14, 37, 32, 635, DateTimeKind.Utc);

    // The last number is the extra ticks the row got in InitialCreate.
    // For a new row, make a new id and use 0.
    public static readonly Category[] Categories =
    [
        CreateCategory("8c694ec3-9735-4ce0-b7b8-241fc0990b0c", "Breakfast", 7274),
        CreateCategory("07e17bcd-b2c6-405a-ba83-a28b9815799a", "Lunch", 7279),
        CreateCategory("f84d56cd-5d4c-4b2a-acc9-b85cf48c881d", "Dinner", 7281),
        CreateCategory("71a588c0-3cba-477a-9dbf-72e935e4b905", "Dessert", 7282),
        CreateCategory("20a3da38-9bb6-4856-b15c-250b2cc86811", "Snack", 7299),
        CreateCategory("451028ec-8a05-4a05-a45f-17689585f758", "Beverage", 7301),
    ];

    public static readonly Ingredient[] Ingredients =
    [
        CreateIngredient("11d05171-ed14-4b50-a0c4-7e5d61d88f0f", "Pasta", "g", 7481),
        CreateIngredient("8cd6b4fd-9cbf-4c33-948c-309ed277ee3e", "Rice", "g", 7482),
        CreateIngredient("e7ca2aa1-faf1-4ec7-9a0c-0ec523ce2620", "Butter", "g", 7486),
        CreateIngredient("3c2ff29f-8e44-42a3-b50f-f410c7e179fc", "Olive Oil", "ml", 7488),
        CreateIngredient("927d9a6e-3f51-4353-8a7d-5d7884f36185", "Parmesan", "g", 7489),
        CreateIngredient("11005718-e8d6-4373-bd25-c9aad043bb5a", "Garlic", "cloves", 7490),
        CreateIngredient("bda56feb-6825-46f5-a678-b29dd14498c5", "Onion", "pcs", 7492),
        CreateIngredient("8be265c9-f329-4e62-873f-cd71bae01b70", "Tomato", "pcs", 7493),
        CreateIngredient("dfb950b7-30ff-4afd-9ec6-59be0a7211da", "Chicken Breast", "g", 7494),
        CreateIngredient("65599b80-9e5d-4e35-a06b-afe9b7f2ab4d", "Eggs", "pcs", 7495),
        CreateIngredient("a4383a22-8f91-42bb-bb06-f511f81b9cdb", "Flour", "g", 7498),
        CreateIngredient("128e7dc4-6bc3-4ec2-9d9d-bad88b7e50a5", "Sugar", "g", 7499),
        CreateIngredient("ec4cdf63-517a-4772-ad0d-a4f34d554ff7", "Salt", "to taste", 7501),
        CreateIngredient("6f2dd2b8-f0e7-40ae-a63d-1152b4b940b4", "Black Pepper", "to taste", 7502),
        CreateIngredient("cc1c3adb-b65f-4afe-b2c8-14d6f5eb34fb", "Milk", "ml", 7503),
    ];

    private static Category CreateCategory(string id, string name, int extraTicks) => new()
    {
        Id = Guid.Parse(id),
        Name = name,
        CreatedAt = InitialCreateTime.AddTicks(extraTicks)
    };

    private static Ingredient CreateIngredient(string id, string name, string unit, int extraTicks) => new()
    {
        Id = Guid.Parse(id),
        Name = name,
        Unit = unit,
        CreatedAt = InitialCreateTime.AddTicks(extraTicks)
    };
}
