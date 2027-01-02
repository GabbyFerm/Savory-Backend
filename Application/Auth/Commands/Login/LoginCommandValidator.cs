using Application.Common.Errors;
using Application.Common.Extensions;
using FluentValidation;

namespace Application.Auth.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        // Email validation
        RuleFor(x => x.Email)
            .NotEmpty().WithError(UserErrors.EmailMissing)
            .EmailAddress().WithError(UserErrors.EmailInvalid);

        // Password validation
        RuleFor(x => x.Password)
            .NotEmpty().WithError(UserErrors.PasswordMissing);
    }
}