using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Auth.Commands.Register;

/// <summary>
/// Validator for RegisterCommand
/// </summary>
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        // UserName validation
        RuleFor(x => x.UserName)
            .NotEmpty().WithError(UserErrors.UserNameMissing)
            .MinimumLength(3).WithError(UserErrors.UserNameTooShort)
            .MaximumLength(50).WithError(UserErrors.UserNameTooLong);

        // Email validation
        RuleFor(x => x.Email)
            .NotEmpty().WithError(UserErrors.EmailMissing)
            .EmailAddress().WithError(UserErrors.EmailInvalid);

        // Password validation (match Identity requirements)
        RuleFor(x => x.Password)
            .NotEmpty().WithError(UserErrors.PasswordMissing)
            .MinimumLength(6).WithError(UserErrors.PasswordTooShort)
            .Matches(@"[A-Z]").WithError(UserErrors.PasswordNeedsUppercase)
            .Matches(@"[a-z]").WithError(UserErrors.PasswordNeedsLowercase)
            .Matches(@"[0-9]").WithError(UserErrors.PasswordNeedsDigit);

        // AvatarColor validation (if provided)
        RuleFor(x => x.AvatarColor)
            .Matches(@"^#[0-9A-Fa-f]{6}$").WithError(UserErrors.AvatarColorInvalid)
            .When(x => !string.IsNullOrEmpty(x.AvatarColor));
    }
}