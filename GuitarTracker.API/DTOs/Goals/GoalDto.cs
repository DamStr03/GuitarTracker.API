namespace GuitarTracker.API.DTOs.Goals
{
    public class GoalDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime TargetDate { get; set; }
        public bool IsCompleted { get; set; } = false;
    }
}
