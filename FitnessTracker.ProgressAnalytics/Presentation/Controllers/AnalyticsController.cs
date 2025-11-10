using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FitnessTracker.ProgressAnalytics.Application.Services;
using System.Security.Claims;

namespace FitnessTracker.ProgressAnalytics.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _service;

    public AnalyticsController(AnalyticsService service) => _service = service;

    [HttpGet("{userId}/insights")]
    public async Task<IActionResult> GetInsights(int userId)
    {
        var userIdClaim = int.Parse(User.FindFirst("sub")!.Value);
        if (userId != userIdClaim && !User.IsInRole("Trainer")) return Forbid();

        var insights = await _service.ComputeInsightsAsync(userId);
        return Ok(insights);
    }
}