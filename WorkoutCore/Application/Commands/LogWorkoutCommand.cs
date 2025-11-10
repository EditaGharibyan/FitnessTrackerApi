using MediatR;
using FitnessTracker.Domain.Entities;
using FitnessTracker.WorkoutCore.Application.DTOs;
using FitnessTracker.Domain.Events;
using FitnessTracker.WorkoutCore.Infrastructure.Data;
using MassTransit;

namespace FitnessTracker.WorkoutCore.Application.Commands;

public class LogWorkoutCommand : IRequest<int>
{
    public int UserId { get; set; }
    public LogWorkoutRequest Request { get; set; } = null!;
}

public class LogWorkoutCommandHandler : IRequestHandler<LogWorkoutCommand, int>
{
    private readonly FitnessDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint;

    public LogWorkoutCommandHandler(FitnessDbContext context, IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<int> Handle(LogWorkoutCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var workout = new Workout
            {
                UserId = request.UserId,
                Date = request.Request.Date,
                Type = request.Request.Type
            };
            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var exDto in request.Request.Exercises)
            {
                _context.WorkoutExercises.Add(new WorkoutExercise
                {
                    WorkoutId = workout.Id,
                    ExerciseId = exDto.ExerciseId,
                    Sets = exDto.Sets,
                    Reps = exDto.Reps,
                    Weight = exDto.Weight
                });
            }
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            await _publishEndpoint.Publish(new WorkoutLoggedEvent(workout.Id, request.UserId), cancellationToken);
            return workout.Id;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}