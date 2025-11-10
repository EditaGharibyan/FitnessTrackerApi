namespace FitnessTracker.Domain.Events;

public record WorkoutLoggedEvent(int WorkoutId, int UserId);