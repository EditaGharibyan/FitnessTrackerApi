using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FitnessTracker.WorkoutCore.Application.Commands;
using FitnessTracker.WorkoutCore.Application.DTOs;

namespace FitnessTracker.WorkoutCore.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GoalsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GoalsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("set")]
    public async Task<IActionResult> SetGoal([FromBody] SetGoalRequest request)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var command = new SetGoalCommand { UserId = userId, Request = request };
        var id = await _mediator.Send(command);
        return Ok(new { Id = id });
    }
}