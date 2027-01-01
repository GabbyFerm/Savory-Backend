using FluentAssertions;
using Infrastructure;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.InfrastructureTests;

public class DatabaseRetryTests
{
    [Fact]
    public void Database_ShouldRetryAndWaitForASleepingDatabase()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                // No connection is opened in this test
                ["ConnectionStrings:DefaultConnection"] = "Server=not-used;Database=not-used;Connection Timeout=30",
                ["Jwt:Key"] = "a-test-key-that-is-long-enough-123",
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddInfrastructureServices(configuration);

        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        context.Database.CreateExecutionStrategy().RetriesOnFailure.Should().BeTrue();

        // Waking up takes about a minute, and EF Core does not retry a timeout
        context.Database.GetDbConnection().ConnectionTimeout.Should().BeGreaterThanOrEqualTo(90);
    }
}
