using Api.Routing;
using Application.Dashboard.Queries.GetDashboardStats;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Dashboard statistics endpoints
/// </summary>
[ApiController]
[Route($"{ApiRoutes.V1}/dashboard")]
[Authorize]
public class DashboardController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets dashboard statistics for current user
    /// </summary>
    /// <returns>Dashboard statistics including recipe counts, averages, and recent recipes</returns>
    [HttpGet("stats")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var query = new GetDashboardStatsQuery();
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return ToProblem(result.ErrorType, result.ErrorMessage);
        }

        return Ok(result.Data);
    }
}