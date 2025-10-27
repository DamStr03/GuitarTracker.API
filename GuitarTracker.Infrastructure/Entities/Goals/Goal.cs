using GuitarTracker.Infrastructure.Entities.Practice;
using GuitarTracker.Infrastructure.Entities.User;

namespace GuitarTracker.Infrastructure.Entities.Goals
{
    public class Goal
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime TargetDate {  get; set; }
        public bool IsCompleted { get; set; } = false;
        public ICollection<PracticeSession> PracticeSessions { get; set; } = new List<PracticeSession>();

        // a quel utilisateur appartient cet objectif

        public required string UserId { get; set; }
        public AppUser? User { get; set; }
    }
}
