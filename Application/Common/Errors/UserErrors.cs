using Application.Common.Models;

namespace Application.Common.Errors;

/// <summary>
/// Errors about logging in, signing up and the user's own account
/// </summary>
public static class UserErrors
{
    public static readonly AppError NotAuthenticated =
        new("user.notAuthenticated", "User not authenticated", ErrorType.Unauthorized);

    /// <summary>
    /// The login is still valid, but the account is gone
    /// </summary>
    public static readonly AppError NotFound = new("user.notFound", "User not found", ErrorType.Unauthorized);

    /// <summary>
    /// The same answer for an unknown email and a wrong password, so nobody can find out who has an account
    /// </summary>
    public static readonly AppError InvalidLogin =
        new("user.invalidLogin", "Invalid email or password", ErrorType.Unauthorized);

    public static readonly AppError TooManyLoginAttempts = new(
        "user.tooManyLoginAttempts",
        "Too many failed login attempts. Please try again in a few minutes.",
        ErrorType.TooManyRequests);

    public static readonly AppError TooManyWrongPasswords = new(
        "user.tooManyWrongPasswords",
        "Too many wrong passwords. Please try again in a few minutes.",
        ErrorType.TooManyRequests);

    // The tokens that keep the user logged in
    public static readonly AppError InvalidAccessToken =
        new("user.invalidAccessToken", "Invalid access token", ErrorType.Unauthorized);

    public static readonly AppError InvalidTokenClaims =
        new("user.invalidTokenClaims", "Invalid token claims", ErrorType.Unauthorized);

    public static readonly AppError InvalidRefreshToken =
        new("user.invalidRefreshToken", "Invalid refresh token", ErrorType.Unauthorized);

    public static readonly AppError RefreshTokenExpired =
        new("user.refreshTokenExpired", "Refresh token has expired", ErrorType.Unauthorized);

    // Username
    public static readonly AppError UserNameMissing = new("user.userNameMissing", "Username is required");

    public static readonly AppError UserNameTooShort =
        new("user.userNameTooShort", "Username must be at least 3 characters");

    public static readonly AppError UserNameTooLong =
        new("user.userNameTooLong", "Username must not exceed 50 characters");

    public static readonly AppError UserNameInvalid =
        new("user.userNameInvalid", "Username can only contain the letters a-z, å, ä and ö, digits and the characters - . _ @ +");

    public static readonly AppError UserNameTaken =
        new("user.userNameTaken", "Username is already taken", ErrorType.Conflict);

    // Email
    public static readonly AppError EmailMissing = new("user.emailMissing", "Email is required");

    public static readonly AppError EmailInvalid = new("user.emailInvalid", "Email must be a valid email address");

    public static readonly AppError EmailTaken = new("user.emailTaken", "Email is already taken", ErrorType.Conflict);

    // Password
    public static readonly AppError PasswordMissing = new("user.passwordMissing", "Password is required");

    public static readonly AppError CurrentPasswordMissing =
        new("user.currentPasswordMissing", "Current password is required");

    public static readonly AppError NewPasswordMissing = new("user.newPasswordMissing", "New password is required");

    public static readonly AppError ConfirmPasswordMissing =
        new("user.confirmPasswordMissing", "Confirm password is required");

    public static readonly AppError PasswordTooShort =
        new("user.passwordTooShort", "Password must be at least 6 characters");

    public static readonly AppError PasswordNeedsUppercase =
        new("user.passwordNeedsUppercase", "Password must contain at least one uppercase letter");

    public static readonly AppError PasswordNeedsLowercase =
        new("user.passwordNeedsLowercase", "Password must contain at least one lowercase letter");

    public static readonly AppError PasswordNeedsDigit =
        new("user.passwordNeedsDigit", "Password must contain at least one digit");

    public static readonly AppError PasswordsDiffer = new("user.passwordsDiffer", "Passwords do not match");

    public static readonly AppError WrongPassword = new("user.wrongPassword", "Incorrect password");

    public static readonly AppError AvatarColorInvalid =
        new("user.avatarColorInvalid", "Avatar color must be a valid hex color (e.g., #FF5733)");

    /// <summary>
    /// For the rare reasons from ASP.NET Identity that don't have an error of their own here
    /// </summary>
    public static AppError NotSaved(string reason) => new("user.notSaved", reason);
}
