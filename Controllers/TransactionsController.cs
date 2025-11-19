// /Users/lucas/Desktop/faculdade/tcc/investify/investify/Controllers/TransactionsController.cs
using System.Security.Claims;
using investify.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TransactionsController(AppDbContext db)
    {
        _db = db;
    }

    [Authorize(Roles = "Investor")]
    [HttpGet("my")]
    public async Task<IActionResult> MyTransactions()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var investorId)) return Unauthorized();

        var items = await _db.Transactions
            .Where(t => t.InvestorId == investorId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpGet("for-my-startups")]
    public async Task<IActionResult> TransactionsForMyStartups()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();

        var myIdeaIds = await _db.Ideas.Where(i => i.OwnerId == ownerId).Select(i => i.Id).ToListAsync();

        var items = await _db.Transactions
            .Where(t => myIdeaIds.Contains(t.IdeaId))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return Ok(items);
    }
}