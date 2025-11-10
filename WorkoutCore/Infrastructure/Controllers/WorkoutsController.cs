using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FitnessTracker.WorkoutCore.Application.Commands;
using FitnessTracker.WorkoutCore.Application.DTOs;
using FitnessTracker.WorkoutCore.Application.Queries;

namespace FitnessTracker.WorkoutCore.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkoutsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("log")]
    public async Task<IActionResult> LogWorkout([FromBody] LogWorkoutRequest request)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var command = new LogWorkoutCommand { UserId = userId, Request = request };
        var id = await _mediator.Send(command);
        return Ok(new { Id = id });
    }

    [HttpGet]
    public async Task<IActionResult> GetWorkouts([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? type = null, [FromQuery] DateTime? fromDate = null)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var query = new GetWorkoutsQuery
        {
            UserId = userId,
            Page = page,
            PageSize = pageSize,
            Type = type,
            FromDate = fromDate
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{clientId}")]
    [Authorize(Roles = "Trainer")]
    public async Task<IActionResult> GetClientWorkouts(int clientId, [FromQuery] int page = 1)
    {
        var query = new GetWorkoutsQuery { UserId = clientId, Page = page };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}