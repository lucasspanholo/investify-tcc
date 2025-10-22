using investify.Data;
using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StartupController : BaseController
{
    private readonly ILogger<StartupController> _logger;
    public StartupController(AppDbContext context, ILogger<StartupController> logger) : base(context)
    {
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ideas = await _context.Ideas.AsNoTracking().ToListAsync();
        return Ok(ideas);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStartupDto dto)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!string.Equals(role, "Startup", StringComparison.OrdinalIgnoreCase))
        {
            return Forbid();
        }

        var startup = new Startup
        {
            Name = dto.Name,
            Description = dto.Description,
            ValorSolicitado = dto.ValorSolicitado,
            PercentualEquity = dto.PercentualEquity,
            VideoPitchUrl = dto.VideoPitchUrl,
            DataSubmissao = DateTime.UtcNow,
        };

        await _context.Ideas.AddAsync(startup);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Startup created: {Name}", startup.Name);
        return Ok(new { id = startup.Id });
    }
}

public class CreateStartupDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal ValorSolicitado { get; set; }
    public decimal PercentualEquity { get; set; }
    public string VideoPitchUrl { get; set; } = string.Empty;
}