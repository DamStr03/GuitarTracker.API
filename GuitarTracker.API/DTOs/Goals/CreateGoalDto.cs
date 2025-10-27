using System.ComponentModel.DataAnnotations;

namespace GuitarTracker.API.DTOs.Goals
{
    public class CreateGoalDto
    {
        [Required]
        public required string Title { get; set; }
        public string? Description { get; set; }

        [Required]
        public DateTime TargetDate { get; set; }
    }
}
