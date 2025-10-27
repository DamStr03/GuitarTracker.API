using System.Security.Claims;
using GuitarTracker.API.DTOs.Practice;
using GuitarTracker.API.Services;
using GuitarTracker.Infrastructure.Entities.Practice;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuitarTracker.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PracticeSessionsController : ControllerBase
{
    private readonly PracticeSessionService _service;

    public PracticeSessionsController(PracticeSessionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PracticeSessionDto>>> GetSessions()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var sessionsDto = await _service.GetUserSessionsAsync(userId);
        return Ok(sessionsDto);
    }

    [HttpGet("{id}", Name = "GetSessionById")]
    public async Task<ActionResult<PracticeSessionDto>> GetSessionById(int id)
    {
        var session = await _service.GetSessionByIdAsync(id);
        if (session == null) return NotFound();

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (session.AppUserId != userId) return Forbid();

        // il faudrait mapper vers un DTO ici, mais jr simplifie pour l'instant
        return Ok(session);
    }

    [HttpPost]
    public async Task<ActionResult<PracticeSessionDto>> CreateSession(CreateSessionDto sessionDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var newSession = new PracticeSession
        {
            Date = sessionDto.Date,
            DurationInMinutes = sessionDto.DurationInMinutes,
            Notes = sessionDto.Notes,
            VideoUrl = sessionDto.VideoUrl,
            GoalId = sessionDto.GoalId,
            AppUserId = userId
        };

        var sessionToReturn = await _service.AddSessionAsync(newSession);

        return CreatedAtAction(nameof(GetSessionById), new { id = sessionToReturn.Id }, sessionToReturn);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSession(int id, CreateSessionDto sessionDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var session = await _service.GetSessionByIdAsync(id);
        if (session == null) return NotFound();
        if (session.AppUserId != userId) return Forbid();

        session.Date = sessionDto.Date;
        session.DurationInMinutes = sessionDto.DurationInMinutes;
        session.Notes = sessionDto.Notes;
        session.VideoUrl = sessionDto.VideoUrl;
        session.GoalId = sessionDto.GoalId;

        await _service.UpdateSessionAsync(session);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var session = await _service.GetSessionByIdAsync(id);
        if (session == null) return NotFound();
        if (session.AppUserId != userId) return Forbid();

        await _service.DeleteSessionAsync(id);

        return NoContent();
    }
}