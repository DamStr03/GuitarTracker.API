using System.ComponentModel.DataAnnotations;

namespace GuitarTracker.API.DTOs.Practice;

public class CreateSessionDto
{
    [Required]
    public DateTime Date { get; set; }

    [Required]
    [Range(1, 600)] // entre 1 et 600 minutes
    public int DurationInMinutes { get; set; }
    public string? Notes { get; set; }
    public string? VideoUrl { get; set; }
    public int? GoalId { get; set; }
}