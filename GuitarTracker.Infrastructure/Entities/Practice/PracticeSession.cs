using GuitarTracker.Infrastructure.Entities.Goals;
using GuitarTracker.Infrastructure.Entities.User;

namespace GuitarTracker.Infrastructure.Entities.Practice
{
    public class PracticeSession
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public int DurationInMinutes { get; set; }
        public string ?Notes { get; set; }
        public string? VideoUrl { get; set; }
        public int? GoalId { get; set; }
        public Goal? Goal { get; set; }

        // relations 
        public required string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public ICollection<SessionContent> SessionContent { get; set; } = new List<SessionContent>();
    }
}
