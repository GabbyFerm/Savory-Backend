using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Profile.Commands.ChangePassword;

/// <summary>
/// Validator for ChangePasswordCommand
/// </summary>
public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        // Current password validation
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithError(UserErrors.CurrentPasswordMissing);

        // New password validation (match Identity requirements)
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithError(UserErrors.NewPasswordMissing)
            .MinimumLength(6).WithError(UserErrors.PasswordTooShort)
            .Matches(@"[A-Z]").WithError(UserErrors.PasswordNeedsUppercase)
            .Matches(@"[a-z]").WithError(UserErrors.PasswordNeedsLowercase)
            .Matches(@"[0-9]").WithError(UserErrors.PasswordNeedsDigit);

        // Confirm password validation
        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithError(UserErrors.ConfirmPasswordMissing)
            .Equal(x => x.NewPassword).WithError(UserErrors.PasswordsDiffer);
    }
}