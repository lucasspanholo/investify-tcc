using System.Security.Claims;
using investify.Data;
using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProgramsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProgramsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? type)
    {
        var query = _db.PartnerPrograms.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.Name.ToLower().Contains(q.ToLower()) || p.Description.ToLower().Contains(q.ToLower()) || p.OrganizationName.ToLower().Contains(q.ToLower()));
        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(p => p.Type.ToLower() == type.ToLower());
        var items = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [Authorize(Roles = "Partner")]
    [HttpGet("my")]
    public async Task<IActionResult> MyPrograms()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        var items = await _db.PartnerPrograms.Where(p => p.OwnerId == ownerId).OrderByDescending(p => p.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [Authorize(Roles = "Partner")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProgramDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();

        var program = new PartnerProgram
        {
            Name = dto.Name,
            Description = dto.Description,
            OrganizationName = dto.OrganizationName,
            Type = dto.Type,
            OwnerId = ownerId
        };
        program.Initialize();

        _db.PartnerPrograms.Add(program);
        await _db.SaveChangesAsync();
        return Ok(program);
    }

    [Authorize(Roles = "Partner")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProgramDto dto)
    {
        var program = await _db.PartnerPrograms.FindAsync(id);
        if (program == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (program.OwnerId != ownerId) return Forbid();

        program.Name = dto.Name ?? program.Name;
        program.Description = dto.Description ?? program.Description;
        program.OrganizationName = dto.OrganizationName ?? program.OrganizationName;
        program.Type = dto.Type ?? program.Type;
        program.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(program);
    }

    [Authorize(Roles = "Partner")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var program = await _db.PartnerPrograms.FindAsync(id);
        if (program == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (program.OwnerId != ownerId) return Forbid();

        _db.PartnerPrograms.Remove(program);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Partner")]
    [HttpPost("{programId:guid}/startups/{ideaId:guid}")]
    public async Task<IActionResult> AddStartup(Guid programId, Guid ideaId)
    {
        var program = await _db.PartnerPrograms.FindAsync(programId);
        if (program == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (program.OwnerId != ownerId) return Forbid();

        var idea = await _db.Ideas.FindAsync(ideaId);
        if (idea == null) return NotFound();

        var exists = await _db.IdeaPrograms.AnyAsync(ip => ip.IdeaId == ideaId && ip.ProgramId == programId);
        if (!exists)
        {
            var link = new IdeaProgram { IdeaId = ideaId, ProgramId = programId };
            link.Initialize();
            _db.IdeaPrograms.Add(link);
            await _db.SaveChangesAsync();
            return Ok(link);
        }
        return Ok();
    }

    [HttpGet("{programId:guid}/startups")]
    public async Task<IActionResult> GetStartups(Guid programId)
    {
        var program = await _db.PartnerPrograms.FindAsync(programId);
        if (program == null) return NotFound();

        var items = await _db.IdeaPrograms
            .Where(ip => ip.ProgramId == programId)
            .Join(_db.Ideas, ip => ip.IdeaId, i => i.Id, (ip, i) => new { i.Id, i.Name, i.Sector, i.Stage, ip.CreatedAt })
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return Ok(items);
    }

    public record CreateProgramDto(string Name, string Description, string OrganizationName, string Type);
    public record UpdateProgramDto(string? Name, string? Description, string? OrganizationName, string? Type);
}