namespace GuitarTracker.API.DTOs.Goals;

public class UpdateGoalDto
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime TargetDate { get; set; }
    public bool IsCompleted { get; set; }
}
