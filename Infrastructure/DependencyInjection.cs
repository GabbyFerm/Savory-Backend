using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Infrastructure;

public static class DependencyInjection
{
    // HMAC SHA-256 needs a key of at least 256 bits
    private const int MinimumJwtKeyBytes = 32;

    // The free Azure database sleeps when nobody uses it, and needs about a minute to wake up
    private const int MinimumConnectTimeoutSeconds = 90;

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                WaitForSleepingDatabase(configuration.GetConnectionString("DefaultConnection")),
                sqlServer =>
                {
                    sqlServer.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);

                    // Try again when the database answers that it is not ready yet.
                    // A connection that times out is not tried again, see WaitForSleepingDatabase.
                    sqlServer.EnableRetryOnFailure();
                }));

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            // Password settings
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;

            // User settings
            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters += "åäöÅÄÖ";

            // Lockout settings - stops someone from guessing a password over and over
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // JWT Authentication
        var jwtKey = GetRequiredJwtKey(configuration);
        var jwtIssuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer not configured");
        var jwtAudience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience not configured");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false; // Set to true in production
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ClockSkew = TimeSpan.Zero // Remove delay of token expiration
                };
            });

        // Register repositories
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IRecipeRepository, RecipeRepository>();
        services.AddScoped<IIngredientRepository, IngredientRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();

        // Register services
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IImageService, ImageService>();

        // Add HTTP context accessor (needed to access HttpContext)
        services.AddHttpContextAccessor();

        // Register CurrentUserService
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }

    /// <summary>
    /// Reads the key that signs all login tokens, and stops the API from starting without a usable one
    /// </summary>
    private static string GetRequiredJwtKey(IConfiguration configuration)
    {
        var jwtKey = configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            throw new InvalidOperationException(
                "Jwt:Key is missing. Set it with user secrets on your computer, or as Jwt__Key in Azure.");
        }

        if (Encoding.UTF8.GetByteCount(jwtKey) < MinimumJwtKeyBytes)
        {
            throw new InvalidOperationException(
                $"Jwt:Key is too short. It must be at least {MinimumJwtKeyBytes} characters.");
        }

        return jwtKey;
    }

    /// <summary>
    /// Gives each connection attempt enough time for the database to wake up.
    /// </summary>
    /// <remarks>
    /// EF Core never retries a timeout, because a timed out command may still have been saved.
    /// So one attempt must be able to wait for the whole wake-up.
    /// </remarks>
    private static string? WaitForSleepingDatabase(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return connectionString;
        }

        var builder = new SqlConnectionStringBuilder(connectionString);
        builder.ConnectTimeout = Math.Max(builder.ConnectTimeout, MinimumConnectTimeoutSeconds);
        return builder.ConnectionString;
    }
}
