using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Tests.InfrastructureTests;

public class MigrationTests
{
    [Fact]
    public void Model_Should_Match_Latest_Migration()
    {
        // Arrange - only the model is compared, so the database is never contacted
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=not-used;Database=not-used")
            .Options;

        using var context = new ApplicationDbContext(options);

        // Act
        var hasPendingChanges = context.Database.HasPendingModelChanges();

        // Assert - fails if seed data is random, or if a migration is missing
        hasPendingChanges.Should().BeFalse();
    }
}
