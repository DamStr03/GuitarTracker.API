using GuitarTracker.API.DTOs.Practice;
using GuitarTracker.Infrastructure.Data;
using GuitarTracker.Infrastructure.Entities.Practice;
using Microsoft.EntityFrameworkCore;

namespace GuitarTracker.API.Services;

public class PracticeSessionService
{
    private readonly DataContext _context;

    public PracticeSessionService(DataContext context)
    {
        _context = context;
    }

    public async Task<List<PracticeSessionDto>> GetUserSessionsAsync(string userId)
    {
        return await _context.PracticeSessions
            .Where(s => s.AppUserId == userId)
            .Include(s => s.Goal)
            .Select(s => new PracticeSessionDto
            {
                Id = s.Id,
                Date = s.Date,
                DurationInMinutes = s.DurationInMinutes,
                Notes = s.Notes,
                VideoUrl = s.VideoUrl,
                GoalId = s.GoalId,
                GoalTitle = s.Goal != null ? s.Goal.Title : null
            })
            .ToListAsync();
    }

    public async Task<PracticeSession?> GetSessionByIdAsync(int id)
    {
        return await _context.PracticeSessions.FindAsync(id);
    }

    public async Task<PracticeSessionDto> AddSessionAsync(PracticeSession newSession)
    {
        await _context.PracticeSessions.AddAsync(newSession);
        await _context.SaveChangesAsync();

        var createdSession = await _context.PracticeSessions
            .Include(s => s.Goal)
            .FirstOrDefaultAsync(s => s.Id == newSession.Id);

        if (createdSession == null)
            throw new Exception("Erreur lors de la récupération de la session.");

        return new PracticeSessionDto
        {
            Id = createdSession.Id,
            Date = createdSession.Date,
            DurationInMinutes = createdSession.DurationInMinutes,
            Notes = createdSession.Notes,
            VideoUrl = createdSession.VideoUrl,
            GoalId = createdSession.GoalId,
            GoalTitle = createdSession.Goal?.Title
        };
    }

    public async Task UpdateSessionAsync(PracticeSession session)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSessionAsync(int id)
    {
        var session = await GetSessionByIdAsync(id);
        if (session != null)
        {
            _context.PracticeSessions.Remove(session);
            await _context.SaveChangesAsync();
        }
    }
}