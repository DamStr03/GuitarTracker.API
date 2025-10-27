using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using GuitarTracker.Infrastructure.Data;

namespace GuitarTracker.Infrastructure.Factories
{
    public class DataContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();

            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=GuitarTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new DataContext(optionsBuilder.Options);
        }
    }
}