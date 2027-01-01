namespace Api.RateLimiting;

/// <summary>
/// How many requests one visitor (IP address) can send.
/// The values can be changed under "RateLimiting" in the configuration
/// </summary>
public class RateLimitSettings
{
    public const string SectionName = "RateLimiting";

    /// <summary>All requests to the API together</summary>
    public int RequestsPerMinute { get; set; } = 300;

    /// <summary>Requests where a password can be guessed: login and change password</summary>
    public int PasswordAttemptsPerMinute { get; set; } = 10;

    /// <summary>New accounts</summary>
    public int RegistrationsPerHour { get; set; } = 10;
}
