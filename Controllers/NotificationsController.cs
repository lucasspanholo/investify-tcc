// C#: /Users/lucas/Desktop/faculdade/tcc/investify/investify/Controllers/NotificationsController.cs
using System.Security.Claims;
using investify.Data;
using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotificationsController(AppDbContext db)
    {
        _db = db;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var items = await _db.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [Authorize]
    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var n = await _db.Notifications.FindAsync(id);
        if (n == null || n.UserId != userId) return NotFound();
        n.ReadAt = DateTime.UtcNow;
        n.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(n);
    }

    [Authorize]
    [HttpGet("preferences")]
    public async Task<IActionResult> GetPreferences()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var prefs = await _db.NotificationPreferences.FirstOrDefaultAsync(p => p.UserId == userId);
        if (prefs == null)
        {
            prefs = new NotificationPreference { UserId = userId, PrivateMessages = true, InvestorInterests = true, Meetings = true };
            prefs.Initialize();
            _db.NotificationPreferences.Add(prefs);
            await _db.SaveChangesAsync();
        }
        return Ok(prefs);
    }

    [Authorize]
    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences([FromBody] UpdatePreferencesDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var prefs = await _db.NotificationPreferences.FirstOrDefaultAsync(p => p.UserId == userId);
        if (prefs == null)
        {
            prefs = new NotificationPreference { UserId = userId };
            prefs.Initialize();
            _db.NotificationPreferences.Add(prefs);
        }
        prefs.PrivateMessages = dto.PrivateMessages ?? prefs.PrivateMessages;
        prefs.InvestorInterests = dto.InvestorInterests ?? prefs.InvestorInterests;
        prefs.Meetings = dto.Meetings ?? prefs.Meetings;
        prefs.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(prefs);
    }

    public record UpdatePreferencesDto(bool? PrivateMessages, bool? InvestorInterests, bool? Meetings);
}