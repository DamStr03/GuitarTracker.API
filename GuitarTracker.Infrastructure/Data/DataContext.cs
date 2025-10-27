using GuitarTracker.Infrastructure.Entities.Practice;
using GuitarTracker.Infrastructure.Entities.User;
using GuitarTracker.Infrastructure.Entities.Gear;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GuitarTracker.Infrastructure.Entities.Goals;

namespace GuitarTracker.Infrastructure.Data
{
    public class DataContext : IdentityDbContext<AppUser>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DataContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=GuitarTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        public DbSet<PracticeSession> PracticeSessions { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<SessionContent> SessionContents { get; set; }
        public DbSet<GearItem> GearItems { get; set; }
        public DbSet<Goal> Goals { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}