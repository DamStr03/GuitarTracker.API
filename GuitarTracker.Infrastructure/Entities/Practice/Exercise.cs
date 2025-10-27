namespace GuitarTracker.Infrastructure.Entities.Practice
{
    public class Exercise
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; } // Ex: "Gamme", "Shred", "Technique"
    }
}
