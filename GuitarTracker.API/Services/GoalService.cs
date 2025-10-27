using GuitarTracker.API.DTOs.Goals;
using GuitarTracker.Infrastructure.Data;
using GuitarTracker.Infrastructure.Entities.Goals;
using Microsoft.EntityFrameworkCore;

namespace GuitarTracker.API.Services;

public class GoalService
{
    private readonly DataContext _context;

    public GoalService(DataContext context)
    {
        _context = context;
    }

    public async Task<List<GoalDto>> GetUserGoalsAsync(string userId)
    {
        return await _context.Goals
            .Where(g => g.UserId == userId)
            .Select(g => new GoalDto
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                StartDate = g.StartDate,
                TargetDate = g.TargetDate,
                IsCompleted = g.IsCompleted
            })
            .ToListAsync();
    }

    public async Task<Goal?> GetGoalByIdAsync(int id)
    {
        return await _context.Goals.FindAsync(id);
    }

    public async Task<Goal> AddGoalAsync(Goal newGoal)
    {
        await _context.Goals.AddAsync(newGoal);
        await _context.SaveChangesAsync();
        return newGoal;
    }

    public async Task UpdateGoalAsync(Goal goal)
    {
        _context.Goals.Update(goal);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteGoalAsync(Goal goal)
    {
        _context.Goals.Remove(goal);
        await _context.SaveChangesAsync();
    }
}