using System.Text;
using System.Text.Json;
using FitnessTracker.WorkoutCore.Application.DTOs;

namespace FitnessTracker.WorkoutCore.Presentation.Middleware;

public class WorkoutValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<WorkoutValidationMiddleware> _logger;

    public WorkoutValidationMiddleware(RequestDelegate next, ILogger<WorkoutValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant();
        if (path?.StartsWith("/api/workouts/log") == true)
        {
            context.Request.EnableBuffering();
            var buffer = new byte[Convert.ToInt32(context.Request.ContentLength)];
            await context.Request.Body.ReadAsync(buffer);
            context.Request.Body.Position = 0;

            var requestJson = Encoding.UTF8.GetString(buffer);
            var request = JsonSerializer.Deserialize<LogWorkoutRequest>(requestJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (request != null && request.Exercises != null)
            {
                foreach (var ex in request.Exercises)
                {
                    if (ex.Sets < 1 || ex.Sets > 20)
                        throw new ArgumentException("Sets must be between 1-20");
                    if (ex.Reps < 1 || ex.Reps > 50)
                        throw new ArgumentException("Reps must be between 1-50");
                    if (ex.Weight < 0 || ex.Weight > 1000)
                        throw new ArgumentException("Weight must be between 0-1000kg");
                }
            }

            context.Request.Body.Position = 0;
        }

        await _next(context);
    }
}