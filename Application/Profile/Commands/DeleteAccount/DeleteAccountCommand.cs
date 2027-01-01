using Application.Common.Models;
using MediatR;

namespace Application.Profile.Commands.DeleteAccount;

/// <summary>
/// Command to delete the current user's account and everything the user has made
/// </summary>
public class DeleteAccountCommand : IRequest<OperationResult<bool>>
{
    /// <summary>
    /// The user's password, so nobody else can delete the account from an unlocked computer
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
