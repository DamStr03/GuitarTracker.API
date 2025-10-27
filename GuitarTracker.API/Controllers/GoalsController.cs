using GuitarTracker.API.DTOs.Goals;
using GuitarTracker.API.Services;
using GuitarTracker.Infrastructure.Entities.Goals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GuitarTracker.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class GoalsController : ControllerBase
{
    private readonly GoalService _goalService;

    public GoalsController(GoalService goalService)
    {
        _goalService = goalService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GoalDto>>> GetMyGoals()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var goals = await _goalService.GetUserGoalsAsync(userId);
        return Ok(goals);
    }

    [HttpPost]
    public async Task<ActionResult<GoalDto>> CreateGoal(CreateGoalDto createDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var newGoal = new Goal
        {
            Title = createDto.Title,
            Description = createDto.Description,
            TargetDate = createDto.TargetDate,
            UserId = userId
        };

        await _goalService.AddGoalAsync(newGoal);

        var dtoToReturn = new GoalDto
        {
            Id = newGoal.Id,
            Title = newGoal.Title,
            Description = newGoal.Description,
            StartDate = newGoal.StartDate,
            TargetDate = newGoal.TargetDate,
            IsCompleted = newGoal.IsCompleted
        };

        return CreatedAtAction(nameof(GetMyGoals), dtoToReturn);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGoal(int id, UpdateGoalDto updateDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var goal = await _goalService.GetGoalByIdAsync(id);

        if (goal == null)
        {
            return NotFound();
        }

        if (goal.UserId != userId)
        {
            return Forbid();
        }

        goal.Title = updateDto.Title;
        goal.Description = updateDto.Description;
        goal.TargetDate = updateDto.TargetDate;
        goal.IsCompleted = updateDto.IsCompleted;

        await _goalService.UpdateGoalAsync(goal);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGoal(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // D'abord, récupérer l'objectif via le service
        var goal = await _goalService.GetGoalByIdAsync(id);

        if (goal == null)
        {
            return NotFound();
        }

        if (goal.UserId != userId)
        {
            return Forbid();
        }

        await _goalService.DeleteGoalAsync(goal);

        return NoContent();
    }
}
