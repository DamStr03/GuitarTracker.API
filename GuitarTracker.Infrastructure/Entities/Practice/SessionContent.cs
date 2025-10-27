namespace GuitarTracker.Infrastructure.Entities.Practice
{
    public class SessionContent
    {
        public int Id { get; set; }
        public int PracticeSessionId { get; set; }
        public required PracticeSession PracticeSession { get; set; }

        public int? SongId { get; set; }
        public Song? Song { get; set; }

        public int? ExerciseId { get; set; }
        public  Exercise? Exercise { get; set; }

    }
}
