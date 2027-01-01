using Api.RateLimiting;
using Api.Routing;
using Application.Profile.Commands.ChangePassword;
using Application.Profile.Commands.DeleteAccount;
using Application.Profile.Commands.UpdateProfile;
using Application.Profile.Queries.GetProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

/// <summary>
/// User profile management endpoints
/// </summary>
[ApiController]
[Route($"{ApiRoutes.V1}/profile")]
[Authorize]
public class ProfileController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ProfileController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets current user's profile
    /// </summary>
    /// <returns>User profile information</returns>
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var query = new GetProfileQuery();
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return ToProblem(result.ErrorType, result.ErrorMessage);
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Updates current user's profile
    /// </summary>
    /// <param name="command">Profile update data</param>
    /// <returns>Updated user profile</returns>
    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return ToProblem(result.ErrorType, result.ErrorMessage);
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Changes current user's password
    /// </summary>
    /// <param name="command">Password change data</param>
    /// <returns>New tokens, because the old refresh token stops working</returns>
    [HttpPut("password")]
    [EnableRateLimiting(RateLimitPolicies.PasswordAttempts)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return ToProblem(result.ErrorType, result.ErrorMessage);
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Deletes current user's account, recipes, images and own ingredients. This can't be undone
    /// </summary>
    /// <remarks>
    /// POST and not DELETE, because the password is sent in the body and a DELETE request should not have one
    /// </remarks>
    /// <param name="command">The user's password</param>
    /// <returns>No content</returns>
    [HttpPost("deletion")]
    [EnableRateLimiting(RateLimitPolicies.PasswordAttempts)]
    public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return ToProblem(result.ErrorType, result.ErrorMessage);
        }

        return NoContent();
    }
}
