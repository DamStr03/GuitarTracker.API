namespace GuitarTracker.API.DTOs.Practice;

public class PracticeSessionDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int DurationInMinutes { get; set; }
    public string? Notes { get; set; }
    public string? VideoUrl { get; set; }
    public int? GoalId { get; set; }

    // j'ajoute le titre de l'objectif pour faciliter l'affichage côté Angular
    public string? GoalTitle { get; set; }
}
