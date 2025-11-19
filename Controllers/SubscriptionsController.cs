using System.Security.Claims;
using investify.Data;
using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SubscriptionsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("plans")]
    public async Task<IActionResult> Plans([FromQuery] string? audience)
    {
        var q = _db.Plans.AsQueryable();
        if (!string.IsNullOrWhiteSpace(audience))
            q = q.Where(p => p.Audience == audience);
        var items = await q.OrderBy(p => p.Price).ToListAsync();
        return Ok(items);
    }

    [Authorize]
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var plan = await _db.Plans.FindAsync(dto.PlanId);
        if (plan == null) return NotFound();

        var subscription = new Subscription
        {
            UserId = userId,
            PlanId = plan.Id,
            Status = "Pending"
        };
        subscription.Initialize();
        _db.Subscriptions.Add(subscription);

        var payment = new Payment
        {
            SubscriptionId = subscription.Id,
            UserId = userId,
            Amount = plan.Price,
            Method = dto.Method,
            Status = dto.Method == "Card" ? "Paid" : "Pending",
            ReferenceCode = dto.Method == "Card" ? null : Guid.NewGuid().ToString()
        };
        payment.Initialize();
        if (payment.Status == "Paid")
        {
            payment.PaidAt = DateTime.UtcNow;
            subscription.Status = "Active";
            subscription.StartAt = DateTime.UtcNow;
            subscription.EndAt = plan.Period == "Annual" ? DateTime.UtcNow.AddYears(1) : DateTime.UtcNow.AddMonths(1);
        }

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        return Ok(new { subscription, payment });
    }

    [Authorize]
    [HttpPost("{id:guid}/confirm-payment")]
    public async Task<IActionResult> ConfirmPayment(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var subscription = await _db.Subscriptions.FindAsync(id);
        if (subscription == null || subscription.UserId != userId) return NotFound();

        var payment = await _db.Payments
            .Where(p => p.SubscriptionId == id && p.Status == "Pending")
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();

        if (payment == null) return NotFound();

        payment.Status = "Paid";
        payment.PaidAt = DateTime.UtcNow;

        subscription.Status = "Active";
        subscription.StartAt = DateTime.UtcNow;

        var plan = await _db.Plans.FindAsync(subscription.PlanId);
        subscription.EndAt = plan?.Period == "Annual" ? DateTime.UtcNow.AddYears(1) : DateTime.UtcNow.AddMonths(1);

        await _db.SaveChangesAsync();
        return Ok(new { subscription, payment });
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> MySubscriptions()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var items = await _db.Subscriptions.Where(s => s.UserId == userId).OrderByDescending(s => s.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [Authorize]
    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var active = await _db.Subscriptions.AnyAsync(s => s.UserId == userId && s.Status == "Active" && (s.EndAt == null || s.EndAt > DateTime.UtcNow));
        var current = await _db.Subscriptions.Where(s => s.UserId == userId && s.Status == "Active")
            .OrderByDescending(s => s.StartAt).FirstOrDefaultAsync();

        return Ok(new { active, current });
    }

    public record SubscribeDto(Guid PlanId, string Method);
}