namespace Api.RateLimiting;

/// <summary>
/// Names of the stricter limits. An endpoint uses one with [EnableRateLimiting]
/// </summary>
public static class RateLimitPolicies
{
    public const string PasswordAttempts = "password-attempts";
    public const string Registration = "registration";
}
