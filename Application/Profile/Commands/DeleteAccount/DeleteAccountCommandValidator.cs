using FluentValidation;

namespace Application.Profile.Commands.DeleteAccount;

/// <summary>
/// Validator for DeleteAccountCommand
/// </summary>
public class DeleteAccountCommandValidator : AbstractValidator<DeleteAccountCommand>
{
    public DeleteAccountCommandValidator()
    {
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
