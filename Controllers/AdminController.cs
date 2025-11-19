using System.Security.Claims;
using investify.Data;
using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) { _db = db; }

    [HttpGet("pending/startups")]
    public async Task<IActionResult> PendingStartups()
    {
        var items = await _db.Ideas.Where(i => i.ApprovalStatus == "Pending").OrderBy(i => i.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [HttpPost("startups/{id:guid}/status")]
    public async Task<IActionResult> SetStartupStatus(Guid id, [FromBody] SetStatusDto dto)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        idea.ApprovalStatus = dto.Status;
        idea.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(idea);
    }

    [HttpGet("pending/users")]
    public async Task<IActionResult> PendingUsers()
    {
        var items = await _db.Users.Where(u => u.VerificationStatus == "Pending").OrderBy(u => u.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [HttpPost("users/{id:guid}/verify")]
    public async Task<IActionResult> VerifyUser(Guid id, [FromBody] VerifyUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        user.VerificationStatus = dto.Status;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { user.Id, user.Name, user.Email, user.Role, user.VerificationStatus });
    }

    [HttpGet("metrics")]
    public async Task<IActionResult> Metrics()
    {
        var now = DateTime.UtcNow;
        var since = now.AddDays(-30);
        var activeUsers = await _db.Users.CountAsync(u => u.CreatedAt >= since);
        var totalUsers = await _db.Users.CountAsync();
        var pitches = await _db.PitchVideos.CountAsync() + await _db.PitchAttachments.CountAsync();
        var investments = await _db.Transactions.CountAsync();
        var proposals = await _db.Proposals.CountAsync();
        var startupsApproved = await _db.Ideas.CountAsync(i => i.ApprovalStatus == "Approved");
        return Ok(new { totalUsers, activeUsers, pitches, proposals, investments, startupsApproved });
    }

    [HttpGet("plans")]
    public async Task<IActionResult> Plans() => Ok(await _db.Plans.OrderBy(p => p.Price).ToListAsync());

    [HttpPost("plans")]
    public async Task<IActionResult> CreatePlan([FromBody] CreatePlanDto dto)
    {
        var plan = new Plan { Name = dto.Name, Audience = dto.Audience, Price = dto.Price, Period = dto.Period };
        plan.Initialize();
        _db.Plans.Add(plan);
        await _db.SaveChangesAsync();
        return Ok(plan);
    }

    [HttpPut("plans/{id:guid}")]
    public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] UpdatePlanDto dto)
    {
        var plan = await _db.Plans.FindAsync(id);
        if (plan == null) return NotFound();
        plan.Name = dto.Name ?? plan.Name;
        plan.Audience = dto.Audience ?? plan.Audience;
        plan.Price = dto.Price ?? plan.Price;
        plan.Period = dto.Period ?? plan.Period;
        plan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(plan);
    }

    [HttpDelete("plans/{id:guid}")]
    public async Task<IActionResult> DeletePlan(Guid id)
    {
        var plan = await _db.Plans.FindAsync(id);
        if (plan == null) return NotFound();
        _db.Plans.Remove(plan);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("payments")]
    public async Task<IActionResult> Payments([FromQuery] string? status)
    {
        var q = _db.Payments.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(p => p.Status == status);
        var items = await q.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [HttpPost("payments/{id:guid}/status")]
    public async Task<IActionResult> SetPaymentStatus(Guid id, [FromBody] SetPaymentStatusDto dto)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment == null) return NotFound();
        payment.Status = dto.Status;
        payment.PaidAt = dto.Status == "Paid" ? DateTime.UtcNow : payment.PaidAt;
        payment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(payment);
    }

    [HttpGet("reports")]
    public async Task<IActionResult> Reports([FromQuery] string? status)
    {
        var q = _db.Reports.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(r => r.Status == status);
        var items = await q.OrderBy(r => r.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [HttpPost("reports/{id:guid}/status")]
    public async Task<IActionResult> SetReportStatus(Guid id, [FromBody] SetReportStatusDto dto)
    {
        var report = await _db.Reports.FindAsync(id);
        if (report == null) return NotFound();
        report.Status = dto.Status;
        report.Notes = dto.Notes;
        report.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(report);
    }

    [HttpDelete("pitch/comments/{id:guid}")]
    public async Task<IActionResult> DeletePitchComment(Guid id)
    {
        var comment = await _db.PitchComments.FindAsync(id);
        if (comment == null) return NotFound();
        _db.PitchComments.Remove(comment);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    public record SetStatusDto(string Status);
    public record VerifyUserDto(string Status);
    public record CreatePlanDto(string Name, string Audience, double Price, string Period);
    public record UpdatePlanDto(string? Name, string? Audience, double? Price, string? Period);
    public record SetPaymentStatusDto(string Status);
    public record SetReportStatusDto(string Status, string? Notes);
}