using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.WorkoutCore.Application.DTOs;

public class LogWorkoutRequest
{
    public DateTime Date { get; set; } = DateTime.UtcNow;
    [Required]
    public string Type { get; set; } = string.Empty;
    public List<WorkoutExerciseDto> Exercises { get; set; } = new();
}

public class WorkoutExerciseDto
{
    [Required]
    public int ExerciseId { get; set; }
    [Range(1, 20)]
    public int Sets { get; set; }
    [Range(1, 50)]
    public int Reps { get; set; }
    [Range(0, 1000)]
    public decimal Weight { get; set; }
}

public class WorkoutDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;
    public List<WorkoutExerciseDto> Exercises { get; set; } = new();
}

public class PaginatedWorkoutsResponse
{
    public List<WorkoutDto> Workouts { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
}

public class SetGoalRequest
{
    [Required]
    public string Description { get; set; } = string.Empty;
    public DateTime TargetDate { get; set; } = DateTime.UtcNow.AddDays(30);
}