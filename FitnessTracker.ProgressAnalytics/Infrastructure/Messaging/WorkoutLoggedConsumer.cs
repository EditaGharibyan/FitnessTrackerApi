using MassTransit;
using FitnessTracker.Domain.Events;
using FitnessTracker.ProgressAnalytics.Application.Services;

namespace FitnessTracker.ProgressAnalytics.Infrastructure.Messaging;

public class WorkoutLoggedConsumer : IConsumer<WorkoutLoggedEvent>
{
    private readonly AnalyticsService _analyticsService;
    private readonly ILogger<WorkoutLoggedConsumer> _logger;

    public WorkoutLoggedConsumer(AnalyticsService analyticsService, ILogger<WorkoutLoggedConsumer> logger)
    {
        _analyticsService = analyticsService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<WorkoutLoggedEvent> context)
    {
        _logger.LogInformation("Processing workout {WorkoutId} for user {UserId}", context.Message.WorkoutId, context.Message.UserId);
        await _analyticsService.ComputeInsightsAsync(context.Message.UserId);
    }
}