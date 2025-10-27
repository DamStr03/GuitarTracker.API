using GuitarTracker.Infrastructure.Entities.Practice;
using Microsoft.AspNetCore.Identity;

namespace GuitarTracker.Infrastructure.Entities.User
{
    public class AppUser : IdentityUser
    {
        // Un utilisateur peut avoir plusieurs sessions de pratique.
        public ICollection<PracticeSession> PracticeSessions { get; set; } = new List<PracticeSession>();
    }
}
