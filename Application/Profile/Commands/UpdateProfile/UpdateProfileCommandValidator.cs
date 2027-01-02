using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Profile.Commands.UpdateProfile;

/// <summary>
/// Validator for UpdateProfileCommand
/// </summary>
public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        // UserName validation (if provided)
        RuleFor(x => x.UserName)
            .MinimumLength(3).WithError(UserErrors.UserNameTooShort)
            .MaximumLength(50).WithError(UserErrors.UserNameTooLong)
            .When(x => !string.IsNullOrWhiteSpace(x.UserName));

        // Email validation (if provided)
        RuleFor(x => x.Email)
            .EmailAddress().WithError(UserErrors.EmailInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        // AvatarColor validation (if provided)
        RuleFor(x => x.AvatarColor)
            .Matches(@"^#[0-9A-Fa-f]{6}$").WithError(UserErrors.AvatarColorInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.AvatarColor));
    }
}