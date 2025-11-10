using Microsoft.EntityFrameworkCore;
using FitnessTracker.ProgressAnalytics.Infrastructure.Data;
using FitnessTracker.Domain.Entities;
using System.Linq;  

namespace FitnessTracker.ProgressAnalytics.Application.Services;

public class AnalyticsService
{
    private readonly FitnessDbContext _context;

    public AnalyticsService(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<InsightsDto> ComputeInsightsAsync(int userId)
    {
        var weeklyPrs = await _context.WorkoutExercises
            .Include(we => we.Workout)
            .Include(we => we.Exercise)
            .Where(we => we.Workout.UserId == userId && we.Workout.Date >= DateTime.UtcNow.AddDays(-7))
            .GroupBy(we => we.Exercise.Name)
            .Select(g => new { Exercise = g.Key, MaxWeight = g.Max(x => x.Weight) })
            .ToListAsync();

        var workouts = await _context.Workouts
            .Where(w => w.UserId == userId && w.Date >= DateTime.UtcNow.AddDays(-30))
            .OrderBy(w => w.Date)
            .ToListAsync();
        var streak = CalculateStreak(workouts);

        return new InsightsDto
        {
            WeeklyPRs = weeklyPrs.Select(p => new PrDto { Exercise = p.Exercise, MaxWeight = p.MaxWeight }).ToList(),
            StreakDays = streak
        };
    }

    private int CalculateStreak(List<Workout> workouts)
    {
        if (!workouts.Any()) return 0;
        var current = workouts.Last().Date.Date;
        var count = 1;
        foreach (var w in workouts.AsEnumerable().Reverse().Skip(1))
        {
            if (w.Date.Date == current.AddDays(-1))
            {
                count++;
                current = current.AddDays(-1);
            }
            else break;
        }
        return count;
    }
}

public class InsightsDto
{
    public List<PrDto> WeeklyPRs { get; set; } = new();
    public int StreakDays { get; set; }
}

public class PrDto
{
    public string Exercise { get; set; } = string.Empty;
    public decimal MaxWeight { get; set; }
}