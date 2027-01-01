using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Tests.InfrastructureTests;

/// <summary>
/// Custom WebApplicationFactory for integration testing with in-memory database
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // CRITICAL: Set configuration FIRST, before anything else
        builder.UseConfiguration(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ThisIsATestSecretKeyForJWTTokensMinimum32CharactersLong!!!",
                ["Jwt:Issuer"] = "SavoryAPI",
                ["Jwt:Audience"] = "SavoryAPI",
                ["Jwt:ExpiresInMinutes"] = "60",

                // All tests come from the same address, so they would reach the normal limits
                ["RateLimiting:RequestsPerMinute"] = "10000",
                ["RateLimiting:PasswordAttemptsPerMinute"] = "10000",
                ["RateLimiting:RegistrationsPerHour"] = "10000"
            })
            .Build());

        builder.ConfigureServices(services =>
        {
            // Remove the SQL Server setup, because EF Core only allows one provider at a time
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

            // Add in-memory database
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDatabase");
            });

            // Build service provider
            var sp = services.BuildServiceProvider();

            // Ensure database is created
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();
        });
    }
}