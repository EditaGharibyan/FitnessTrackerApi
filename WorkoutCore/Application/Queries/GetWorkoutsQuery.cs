using MediatR;
using FitnessTracker.WorkoutCore.Application.DTOs;
using FitnessTracker.WorkoutCore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FitnessTracker.Domain.Entities;

namespace FitnessTracker.WorkoutCore.Application.Queries;

public class GetWorkoutsQuery : IRequest<PaginatedWorkoutsResponse>
{
    public int UserId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Type { get; set; }
    public DateTime? FromDate { get; set; }
}

public class GetWorkoutsQueryHandler : IRequestHandler<GetWorkoutsQuery, PaginatedWorkoutsResponse>
{
    private readonly FitnessDbContext _context;

    public GetWorkoutsQueryHandler(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedWorkoutsResponse> Handle(GetWorkoutsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<Workout> query = _context.Workouts
            .Where(w => w.UserId == request.UserId);

        if (!string.IsNullOrEmpty(request.Type))
        {
            query = query.Where(w => w.Type == request.Type);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(w => w.Date >= request.FromDate.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        var includedQuery = query
            .Include(w => w.WorkoutExercises)
            .ThenInclude(we => we.Exercise);

        var workouts = await includedQuery
            .OrderByDescending(w => w.Date)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var response = new PaginatedWorkoutsResponse
        {
            Workouts = workouts.Select(w => new WorkoutDto
            {
                Id = w.Id,
                Date = w.Date,
                Type = w.Type,
                Exercises = w.WorkoutExercises.Select(we => new WorkoutExerciseDto
                {
                    ExerciseId = we.ExerciseId,
                    Sets = we.Sets,
                    Reps = we.Reps,
                    Weight = we.Weight
                }).ToList()
            }).ToList(),
            Page = request.Page,
            PageSize = request.PageSize,
            Total = total
        };

        return response;
    }
}