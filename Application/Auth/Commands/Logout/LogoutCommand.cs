using Application.Common.Models;
using MediatR;

namespace Application.Auth.Commands.Logout;

/// <summary>
/// Command to log out, so the refresh token stops working
/// </summary>
public class LogoutCommand : IRequest<OperationResult>
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
