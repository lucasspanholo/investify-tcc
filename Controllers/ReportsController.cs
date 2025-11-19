// /Users/lucas/Desktop/faculdade/tcc/investify/investify/Controllers/ReportsController.cs
using System.Security.Claims;
using investify.Data;
using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) { _db = db; }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReportDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var reporterId)) return Unauthorized();

        var r = new Report { ReporterId = reporterId, TargetType = dto.TargetType, TargetId = dto.TargetId, Reason = dto.Reason, Status = "Open" };
        r.Initialize();
        _db.Reports.Add(r);
        await _db.SaveChangesAsync();
        return Ok(r);
    }

    public record CreateReportDto(string TargetType, Guid TargetId, string Reason);
}