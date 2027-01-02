using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    { }

    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure RecipeIngredient (many-to-many with quantity)
        modelBuilder.Entity<RecipeIngredient>()
            .HasKey(ri => new { ri.RecipeId, ri.IngredientId });

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Recipe)
            .WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.RecipeId);

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Ingredient)
            .WithMany(i => i.RecipeIngredients)
            .HasForeignKey(ri => ri.IngredientId);

        modelBuilder.Entity<RecipeIngredient>()
            .Property(ri => ri.Quantity)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<RecipeIngredient>()
            .Property(ri => ri.Unit)
            .HasMaxLength(20);

        // Without a value the database saves 0, so the version of the API before this column still works.
        // Our code always sets the position. EF Core must know that, or else it thinks that 0 means
        // "no value" and keeps the old position when an ingredient is moved to the first place
        modelBuilder.Entity<RecipeIngredient>()
            .Property(ri => ri.Position)
            .HasDefaultValue(0)
            .ValueGeneratedNever();

        // Configure Recipe -> User relationship
        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.User)
            .WithMany(u => u.Recipes)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);  // Delete recipes when user is deleted

        // Configure Ingredient -> User relationship. OwnerId is empty for shared ingredients.
        // SQL Server does not allow Cascade here, because recipes already cascade from the user.
        // AccountRepository deletes the user's ingredients together with the account.
        modelBuilder.Entity<Ingredient>()
            .HasOne(i => i.Owner)
            .WithMany(u => u.Ingredients)
            .HasForeignKey(i => i.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Recipe -> Category relationship
        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Category)
            .WithMany(c => c.Recipes)
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);  // Don't delete category if recipes exist

        // Rows that every new database starts with
        modelBuilder.Entity<Category>().HasData(SeedData.Categories);
        modelBuilder.Entity<Ingredient>().HasData(SeedData.Ingredients);
    }
}
