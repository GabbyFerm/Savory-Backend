using Microsoft.AspNetCore.Rewrite;

namespace Api.Routing;

/// <summary>
/// TEMPORARY: sends the addresses from before v1 to the new ones, for example /api/recipe to /api/v1/recipes.
/// Delete this file, and its line in Program.cs, when the live frontend only uses /api/v1
/// </summary>
public static class OldRoutesExtensions
{
    public static IApplicationBuilder UseOldRoutes(this IApplicationBuilder app)
    {
        // (?i) ignores upper and lower case. (/.*)? is the rest of the address, which $1 or $2 puts back
        var options = new RewriteOptions()
            .AddRewrite("(?i)^api/recipe(/.*)?$", $"{ApiRoutes.V1}/recipes$1", skipRemainingRules: true)
            .AddRewrite("(?i)^api/category(/.*)?$", $"{ApiRoutes.V1}/categories$1", skipRemainingRules: true)
            .AddRewrite("(?i)^api/ingredient(/.*)?$", $"{ApiRoutes.V1}/ingredients$1", skipRemainingRules: true)
            .AddRewrite("(?i)^api/(auth|profile|dashboard)(/.*)?$", $"{ApiRoutes.V1}/$1$2", skipRemainingRules: true);

        return app.UseRewriter(options);
    }
}
