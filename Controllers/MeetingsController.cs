// C#: /Users/lucas/Desktop/faculdade/tcc/investify/investify/Controllers/MeetingsController.cs
using System.Security.Claims;
using investify.Data;
using investify.Models;
using investify.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeetingsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notif;

    public MeetingsController(AppDbContext db, INotificationService notif)
    {
        _db = db;
        _notif = notif;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMeetingDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var proposal = await _db.Proposals.FindAsync(dto.ProposalId);
        if (proposal == null) return NotFound();

        var idea = await _db.Ideas.FindAsync(proposal.IdeaId);
        if (idea == null) return NotFound();

        var investorId = proposal.InvestorId;
        var entrepreneurId = idea.OwnerId;
        var isParticipant = userId == investorId || userId == entrepreneurId;
        if (!isParticipant) return Forbid();

        var m = new Meeting
        {
            IdeaId = idea.Id,
            ProposalId = proposal.Id,
            InvestorId = investorId,
            EntrepreneurId = entrepreneurId,
            ScheduledAt = dto.ScheduledAt,
            Title = dto.Title,
            Location = dto.Location,
            Status = "Scheduled"
        };
        m.Initialize();
        _db.Meetings.Add(m);
        await _db.SaveChangesAsync();

        foreach (var uid in new[] { investorId, entrepreneurId })
        {
            var prefs = await _db.NotificationPreferences.FirstOrDefaultAsync(x => x.UserId == uid);
            var allow = prefs == null || prefs.Meetings;
            if (allow)
            {
                var n = new Notification { UserId = uid, Type = "Meeting", Title = "Nova reunião", Body = dto.Title, RelatedId = m.Id };
                n.Initialize();
                _db.Notifications.Add(n);
                await _db.SaveChangesAsync();
                var email = await _db.Users.Where(u => u.Id == uid).Select(u => u.Email).FirstAsync();
                _notif.SendEmail(email, "Nova reunião", dto.Title);
                _notif.SendPush(uid, "Nova reunião", dto.Title);
            }
        }

        return Ok(m);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> My()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var items = await _db.Meetings
            .Where(m => m.InvestorId == userId || m.EntrepreneurId == userId)
            .OrderByDescending(m => m.ScheduledAt)
            .ToListAsync();
        return Ok(items);
    }

    public record CreateMeetingDto(Guid ProposalId, DateTime ScheduledAt, string Title, string? Location);
}