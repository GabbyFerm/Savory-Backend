using Api.Configuration;
using Api.ExceptionHandlers;
using Api.Routing;
using Application;
using Infrastructure;
using Serilog;

namespace Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Configure logging
            LoggingConfiguration.ConfigureSerilog();

            try
            {
                Log.Information("Starting Savory API");

                var builder = WebApplication.CreateBuilder(args);

                // Configure Serilog
                builder.Host.UseSerilog();

                // Add services to the container
                ConfigureServices(builder.Services, builder.Configuration, builder.Environment);

                var app = builder.Build();

                // Configure the HTTP request pipeline
                ConfigurePipeline(app);

                Log.Information("Savory API started successfully");

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
                // Only throw if not running migrations
                if (!ex.GetType().Name.Contains("HostAborted"))
                {
                    throw;
                }
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void ConfigureServices(
            IServiceCollection services,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            // API Layer - Controllers and API-specific services
            services.AddControllers();

            // Errors - every error uses the ProblemDetails format. The handlers run in this order
            services.AddProblemDetails();
            services.AddExceptionHandler<ValidationExceptionHandler>();
            services.AddExceptionHandler<UnexpectedExceptionHandler>();

            services.AddEndpointsApiExplorer();
            services.AddSwaggerConfiguration();
            services.AddCorsConfiguration();

            // Application Layer - MediatR, FluentValidation, Behaviours
            services.AddApplicationServices();

            // Infrastructure Layer - Database, Repositories, External Services
            services.AddInfrastructureServices(configuration);
        }

        private static void ConfigurePipeline(WebApplication app)
        {
            // Development-only middleware
            if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Logs every request. Comes before the error handling, so that it logs the final status code
            app.UseSerilogRequestLogging();

            // Global exception handling (must be early in pipeline)
            app.UseExceptionHandler();

            // Adds ProblemDetails to errors without a body, such as 401 when no token is sent
            app.UseStatusCodePages();

            // Standard middleware
            app.UseHttpsRedirection();

            // Keeps the old addresses working. Must come before UseRouting, which picks the endpoint
            app.UseOldRoutes();
            app.UseRouting();

            // CORS - use appropriate policy based on environment
            var corsPolicy = app.Environment.IsDevelopment() ? "Development" : "Production";
            app.UseCors(corsPolicy);

            // Serve static files (images)
            app.UseStaticFiles();

            // Authentication & Authorization 
            app.UseAuthentication();
            app.UseAuthorization();

            // Map controllers
            app.MapControllers();

            // Health check endpoint
            app.MapGet("/health", () => Results.Ok(new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                environment = app.Environment.EnvironmentName
            }))
                .ExcludeFromDescription();
        }
    }
}
// Make Program class accessible for testing
public partial class Program { }