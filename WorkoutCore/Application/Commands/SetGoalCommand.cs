using MediatR;
using FitnessTracker.Domain.Entities;
using FitnessTracker.WorkoutCore.Application.DTOs;
using FitnessTracker.WorkoutCore.Infrastructure.Data;

namespace FitnessTracker.WorkoutCore.Application.Commands;

public class SetGoalCommand : IRequest<int>
{
    public int UserId { get; set; }
    public SetGoalRequest Request { get; set; } = null!;
}

public class SetGoalCommandHandler : IRequestHandler<SetGoalCommand, int>
{
    private readonly FitnessDbContext _context;

    public SetGoalCommandHandler(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(SetGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = new Goal
        {
            UserId = request.UserId,
            Description = request.Request.Description,
            TargetDate = request.Request.TargetDate
        };
        _context.Goals.Add(goal);
        await _context.SaveChangesAsync(cancellationToken);
        return goal.Id;
    }
}