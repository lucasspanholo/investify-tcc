using System.Security.Claims;
using System.IO;
using investify.Data;
using investify.Models;
using investify.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StartupsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notif;

    public StartupsController(AppDbContext db, INotificationService notif)
    {
        _db = db;
        _notif = notif;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? sector, [FromQuery] string? stage)
    {
        var query = _db.Ideas.Where(i => i.ApprovalStatus == "Approved").AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(i => i.Name.ToLower().Contains(q.ToLower()) || i.Description.ToLower().Contains(q.ToLower()));

        if (!string.IsNullOrWhiteSpace(sector))
            query = query.Where(i => i.Sector != null && i.Sector.ToLower().Contains(sector.ToLower()));

        if (!string.IsNullOrWhiteSpace(stage))
            query = query.Where(i => i.Stage != null && i.Stage.ToLower().Contains(stage.ToLower()));

        var items = await query
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new
            {
                i.Id,
                Name = i.Name,
                i.Description,
                i.Sector,
                i.Stage,
                i.SiteUrl,
                i.LinkedinUrl,
                i.OwnerId,
                i.CreatedAt,
                i.UpdatedAt
            })
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpGet("my")]
    public async Task<IActionResult> MyStartups()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();

        var items = await _db.Ideas
            .Where(i => i.OwnerId == ownerId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new
            {
                i.Id,
                Name = i.Name,
                i.Description,
                i.Sector,
                i.Stage,
                i.SiteUrl,
                i.LinkedinUrl,
                i.OwnerId,
                i.CreatedAt,
                i.UpdatedAt
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        return Ok(idea);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIdeaDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();

        var idea = new Idea
        {
            Name = dto.Name,
            Description = dto.Description,
            Sector = dto.Sector,
            Stage = dto.Stage,
            SiteUrl = dto.SiteUrl,
            LinkedinUrl = dto.LinkedinUrl,
            OwnerId = ownerId,
            ApprovalStatus = "Pending"
        };
        idea.Initialize();

        _db.Ideas.Add(idea);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = idea.Id }, idea);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateIdeaDto dto)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();

        idea.Name = dto.Name ?? idea.Name;
        idea.Description = dto.Description ?? idea.Description;
        idea.Sector = dto.Sector ?? idea.Sector;
        idea.Stage = dto.Stage ?? idea.Stage;
        idea.SiteUrl = dto.SiteUrl ?? idea.SiteUrl;
        idea.LinkedinUrl = dto.LinkedinUrl ?? idea.LinkedinUrl;
        // dentro do método de atualização (Update) da ideia/startup
        idea.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(idea);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();

        _db.Ideas.Remove(idea);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost("{id:guid}/pitch/videos")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadPitchVideo(Guid id, IFormFile video, [FromForm] string? title)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();
        var ext = Path.GetExtension(video.FileName).ToLower();
        var allowed = new[] { ".mp4", ".mov", ".webm" };
        if (!allowed.Contains(ext)) return BadRequest(new { message = "Formato de vídeo inválido" });
        var root = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "pitch", "videos", id.ToString());
        Directory.CreateDirectory(root);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(root, fileName);
        using (var stream = new FileStream(fullPath, FileMode.Create))
            await video.CopyToAsync(stream);
        var pv = new PitchVideo { Title = title ?? video.FileName, FilePath = $"/uploads/pitch/videos/{id}/{fileName}", IdeaId = id };
        pv.Initialize();
        _db.PitchVideos.Add(pv);
        await _db.SaveChangesAsync();
        var investors = await _db.Proposals.Where(p => p.IdeaId == id).Select(p => p.InvestorId).Distinct().Take(50).ToListAsync();
        foreach (var inv in investors)
        {
            var n = new Notification { UserId = inv, Type = "PitchUpdate", Title = "Novo pitch", Body = $"Novo vídeo em {idea.Name}", RelatedId = pv.Id };
            n.Initialize();
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            var email = await _db.Users.Where(u => u.Id == inv).Select(u => u.Email).FirstAsync();
            _notif.SendEmail(email, "Novo pitch", $"Novo vídeo publicado em {idea.Name}");
            _notif.SendPush(inv, "Novo pitch", $"Novo vídeo publicado em {idea.Name}");
        }
        return Ok(pv);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost("{id:guid}/pitch/attachments")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadPitchAttachment(Guid id, IFormFile file, [FromForm] string? title)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();
        var ext = Path.GetExtension(file.FileName).ToLower();
        var allowed = new[] { ".pdf", ".ppt", ".pptx" };
        if (!allowed.Contains(ext)) return BadRequest(new { message = "Formato de arquivo inválido" });
        var root = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "pitch", "attachments", id.ToString());
        Directory.CreateDirectory(root);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(root, fileName);
        using (var stream = new FileStream(fullPath, FileMode.Create))
            await file.CopyToAsync(stream);
        var pa = new PitchAttachment { Title = title ?? file.FileName, FilePath = $"/uploads/pitch/attachments/{id}/{fileName}", FileType = ext.Trim('.'), IdeaId = id };
        pa.Initialize();
        _db.PitchAttachments.Add(pa);
        await _db.SaveChangesAsync();
        var investors = await _db.Proposals.Where(p => p.IdeaId == id).Select(p => p.InvestorId).Distinct().Take(50).ToListAsync();
        foreach (var inv in investors)
        {
            var n = new Notification { UserId = inv, Type = "PitchUpdate", Title = "Novo material", Body = $"Novo anexo em {idea.Name}", RelatedId = pa.Id };
            n.Initialize();
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            var email = await _db.Users.Where(u => u.Id == inv).Select(u => u.Email).FirstAsync();
            _notif.SendEmail(email, "Novo material", $"Novo anexo publicado em {idea.Name}");
            _notif.SendPush(inv, "Novo material", $"Novo anexo publicado em {idea.Name}");
        }
        return Ok(pa);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost("{id:guid}/pitch/questions")]
    public async Task<IActionResult> CreatePitchQuestion(Guid id, [FromBody] CreatePitchQuestionDto dto)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();
        var pq = new PitchQuestion { IdeaId = id, Text = dto.Text, OptionsJson = dto.Options != null ? JsonConvert.SerializeObject(dto.Options) : null };
        pq.Initialize();
        _db.PitchQuestions.Add(pq);
        await _db.SaveChangesAsync();
        var investors = await _db.Proposals.Where(p => p.IdeaId == id).Select(p => p.InvestorId).Distinct().Take(50).ToListAsync();
        foreach (var inv in investors)
        {
            var n = new Notification { UserId = inv, Type = "PitchUpdate", Title = "Nova pergunta", Body = $"Nova pergunta em {idea.Name}", RelatedId = pq.Id };
            n.Initialize();
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            var email = await _db.Users.Where(u => u.Id == inv).Select(u => u.Email).FirstAsync();
            _notif.SendEmail(email, "Nova pergunta", $"Nova pergunta adicionada em {idea.Name}");
            _notif.SendPush(inv, "Nova pergunta", $"Nova pergunta adicionada em {idea.Name}");
        }
        return Ok(pq);
    }

    [Authorize(Roles = "Investor")]
    [HttpPost("{id:guid}/pitch/questions/{questionId:guid}/responses")]
    public async Task<IActionResult> AnswerPitchQuestion(Guid id, Guid questionId, [FromBody] AnswerPitchQuestionDto dto)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var question = await _db.PitchQuestions.FindAsync(questionId);
        if (question == null || question.IdeaId != id) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var investorId)) return Unauthorized();
        var pr = new PitchResponse { IdeaId = id, QuestionId = questionId, InvestorId = investorId, AnswerText = dto.Answer };
        pr.Initialize();
        _db.PitchResponses.Add(pr);
        await _db.SaveChangesAsync();
        return Ok(pr);
    }

    [Authorize(Roles = "Investor")]
    [HttpPost("{id:guid}/pitch/comments")]
    public async Task<IActionResult> AddPitchComment(Guid id, [FromBody] AddPitchCommentDto dto)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var investorId)) return Unauthorized();
        var pc = new PitchComment { IdeaId = id, InvestorId = investorId, Content = dto.Content };
        pc.Initialize();
        _db.PitchComments.Add(pc);
        await _db.SaveChangesAsync();
        return Ok(pc);
    }

    [HttpGet("{id:guid}/pitch")]
    public async Task<IActionResult> GetPitch(Guid id)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var videos = await _db.PitchVideos.Where(v => v.IdeaId == id).OrderByDescending(v => v.CreatedAt).ToListAsync();
        var attachments = await _db.PitchAttachments.Where(a => a.IdeaId == id).OrderByDescending(a => a.CreatedAt).ToListAsync();
        var questions = await _db.PitchQuestions.Where(q => q.IdeaId == id).OrderByDescending(q => q.CreatedAt).ToListAsync();
        var comments = await _db.PitchComments.Where(c => c.IdeaId == id).OrderByDescending(c => c.CreatedAt).ToListAsync();
        return Ok(new { videos, attachments, questions, comments });
    }

    [HttpGet("{id:guid}/programs")]
    public async Task<IActionResult> GetProgramsForStartup(Guid id)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var items = await _db.IdeaPrograms
            .Where(ip => ip.IdeaId == id)
            .Join(_db.PartnerPrograms, ip => ip.ProgramId, p => p.Id, (ip, p) => new { p.Id, p.Name, p.OrganizationName, p.Type, ip.CreatedAt })
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        return Ok(items);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost("{id:guid}/programs/{programId:guid}")]
    public async Task<IActionResult> AssociateProgram(Guid id, Guid programId)
    {
        var idea = await _db.Ideas.FindAsync(id);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();
        var program = await _db.PartnerPrograms.FindAsync(programId);
        if (program == null) return NotFound();
        var exists = await _db.IdeaPrograms.AnyAsync(ip => ip.IdeaId == id && ip.ProgramId == programId);
        if (exists) return Ok();
        var link = new IdeaProgram { IdeaId = id, ProgramId = programId };
        link.Initialize();
        _db.IdeaPrograms.Add(link);
        await _db.SaveChangesAsync();
        return Ok(link);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpGet("my/metrics")]
    public async Task<IActionResult> MyMetrics()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        var hasPremium = await _db.Subscriptions.AnyAsync(s => s.UserId == ownerId && s.Status == "Active");
        if (!hasPremium) return Forbid();
        var ideas = await _db.Ideas.Where(i => i.OwnerId == ownerId).ToListAsync();
        var ideaIds = ideas.Select(i => i.Id).ToList();
        var proposals = await _db.Proposals.Where(p => ideaIds.Contains(p.IdeaId)).ToListAsync();
        var accepted = proposals.Where(p => p.Status == "Accepted").ToList();
        var totalAmount = accepted.Sum(p => p.Amount);
        return Ok(new { startups = ideas.Count, proposals = proposals.Count, accepted = accepted.Count, totalAmount });
    }

    public record CreateIdeaDto(string Name, string Description, string? Sector, string? Stage, string? SiteUrl, string? LinkedinUrl);
    public record UpdateIdeaDto(string? Name, string? Description, string? Sector, string? Stage, string? SiteUrl, string? LinkedinUrl);
    public record CreatePitchQuestionDto(string Text, string[]? Options);
    public record AnswerPitchQuestionDto(string Answer);
    public record AddPitchCommentDto(string Content);
}