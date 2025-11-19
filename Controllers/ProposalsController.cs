using System.Security.Claims;
using System.IO;
using investify.Data;
using investify.Models;
using investify.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProposalsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notif;

    public ProposalsController(AppDbContext db, INotificationService notif)
    {
        _db = db;
        _notif = notif;
    }

    [Authorize(Roles = "Investor")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProposalDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var investorId)) return Unauthorized();

        var ideaExists = await _db.Ideas.AnyAsync(i => i.Id == dto.IdeaId);
        if (!ideaExists) return NotFound(new { message = "Startup/Ideia não encontrada" });

        var p = new Proposal
        {
            Description = dto.Description,
            Amount = dto.Amount,
            EquityPercentage = dto.EquityPercentage,
            Terms = dto.Terms,
            IdeaId = dto.IdeaId,
            InvestorId = investorId,
            Status = "Pending"
        };
        p.Initialize();

        _db.Proposals.Add(p);
        await _db.SaveChangesAsync();

        var idea = await _db.Ideas.FindAsync(dto.IdeaId);
        if (idea != null)
        {
            var prefs = await _db.NotificationPreferences.FirstOrDefaultAsync(x => x.UserId == idea.OwnerId);
            var allow = prefs == null || prefs.InvestorInterests;
            if (allow)
            {
                var n = new Notification { UserId = idea.OwnerId, Type = "InvestorInterest", Title = "Novo interesse", Body = $"Proposta para {idea.Name}", RelatedId = p.Id };
                n.Initialize();
                _db.Notifications.Add(n);
                await _db.SaveChangesAsync();
                _notif.SendEmail(await _db.Users.Where(u => u.Id == idea.OwnerId).Select(u => u.Email).FirstAsync(), "Novo interesse", $"Uma proposta foi enviada para {idea.Name}");
                _notif.SendPush(idea.OwnerId, "Novo interesse", $"Uma proposta foi enviada para {idea.Name}");
            }
        }

        return Ok(p);
    }

    [Authorize(Roles = "Investor")]
    [HttpGet("my")]
    public async Task<IActionResult> MyProposals()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var investorId)) return Unauthorized();

        var items = await _db.Proposals
            .Where(p => p.InvestorId == investorId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpGet("for-my-startups")]
    public async Task<IActionResult> ProposalsForMyStartups()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();

        var myIdeaIds = await _db.Ideas.Where(i => i.OwnerId == ownerId).Select(i => i.Id).ToListAsync();

        var items = await _db.Proposals
            .Where(p => myIdeaIds.Contains(p.IdeaId))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusDto dto)
    {
        var proposal = await _db.Proposals.FindAsync(id);
        if (proposal == null) return NotFound();

        // Só dono da ideia pode aceitar/rejeitar
        var idea = await _db.Ideas.FindAsync(proposal.IdeaId);
        if (idea == null) return NotFound();

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();

        proposal.Status = dto.Status;
        proposal.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(proposal);
    }

    [Authorize]
    [HttpPost("{id:guid}/negotiations/messages")]
    public async Task<IActionResult> AddNegotiationMessage(Guid id, [FromBody] AddNegotiationMessageDto dto)
    {
        var proposal = await _db.Proposals.FindAsync(id);
        if (proposal == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var idea = await _db.Ideas.FindAsync(proposal.IdeaId);
        if (idea == null) return NotFound();
        var isParticipant = proposal.InvestorId == userId || idea.OwnerId == userId;
        if (!isParticipant) return Forbid();
        var msg = new NegotiationMessage { ProposalId = id, SenderId = userId, Content = dto.Content };
        msg.Initialize();
        _db.NegotiationMessages.Add(msg);
        await _db.SaveChangesAsync();

        var recipient = userId == proposal.InvestorId ? idea.OwnerId : proposal.InvestorId;
        var prefs = await _db.NotificationPreferences.FirstOrDefaultAsync(x => x.UserId == recipient);
        var allow = prefs == null || prefs.PrivateMessages;
        if (allow)
        {
            var n = new Notification { UserId = recipient, Type = "PrivateMessage", Title = "Nova mensagem", Body = "Você recebeu uma nova mensagem na negociação", RelatedId = proposal.Id };
            n.Initialize();
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            var email = await _db.Users.Where(u => u.Id == recipient).Select(u => u.Email).FirstAsync();
            _notif.SendEmail(email, "Nova mensagem", "Você recebeu uma nova mensagem");
            _notif.SendPush(recipient, "Nova mensagem", "Você recebeu uma nova mensagem");
        }
        return Ok(msg);
    }

    [Authorize]
    [HttpGet("{id:guid}/negotiations/messages")]
    public async Task<IActionResult> GetNegotiationMessages(Guid id)
    {
        var proposal = await _db.Proposals.FindAsync(id);
        if (proposal == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var idea = await _db.Ideas.FindAsync(proposal.IdeaId);
        if (idea == null) return NotFound();
        var isParticipant = proposal.InvestorId == userId || idea.OwnerId == userId;
        if (!isParticipant) return Forbid();
        var items = await _db.NegotiationMessages.Where(m => m.ProposalId == id).OrderByDescending(m => m.CreatedAt).ToListAsync();
        return Ok(items);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost("{id:guid}/contract")] 
    public async Task<IActionResult> GenerateContract(Guid id)
    {
        var proposal = await _db.Proposals.FindAsync(id);
        if (proposal == null) return NotFound();
        var idea = await _db.Ideas.FindAsync(proposal.IdeaId);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();
        var existing = await _db.Contracts.FirstOrDefaultAsync(c => c.ProposalId == id);
        if (existing != null) return Ok(existing);
        var root = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "contracts", id.ToString());
        Directory.CreateDirectory(root);
        var fullPath = Path.Combine(root, "contract.txt");
        var content = $"Startup: {idea.Name}\nValor: {proposal.Amount}\nParticipacao: {proposal.EquityPercentage}\nTermos: {proposal.Terms}";
        await System.IO.File.WriteAllTextAsync(fullPath, content);
        var contract = new Contract { ProposalId = id, DocumentPath = $"/uploads/contracts/{id}/contract.txt", Status = "Created" };
        contract.Initialize();
        _db.Contracts.Add(contract);
        await _db.SaveChangesAsync();
        return Ok(contract);
    }

    [Authorize]
    [HttpPost("{id:guid}/contract/sign")] 
    public async Task<IActionResult> SignContract(Guid id)
    {
        var proposal = await _db.Proposals.FindAsync(id);
        if (proposal == null) return NotFound();
        var idea = await _db.Ideas.FindAsync(proposal.IdeaId);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();
        var contract = await _db.Contracts.FirstOrDefaultAsync(c => c.ProposalId == id);
        if (contract == null) return NotFound();
        if (userId == proposal.InvestorId)
        {
            contract.InvestorSignedAt = DateTime.UtcNow;
        }
        else if (userId == idea.OwnerId)
        {
            contract.EntrepreneurSignedAt = DateTime.UtcNow;
        }
        else return Forbid();
        contract.Status = (contract.InvestorSignedAt.HasValue && contract.EntrepreneurSignedAt.HasValue) ? "FullySigned" : "PartiallySigned";
        contract.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(contract);
    }

    [Authorize(Roles = "Entrepreneur")]
    [HttpPost("{id:guid}/finalize")] 
    public async Task<IActionResult> FinalizeTransaction(Guid id)
    {
        var proposal = await _db.Proposals.FindAsync(id);
        if (proposal == null) return NotFound();
        var idea = await _db.Ideas.FindAsync(proposal.IdeaId);
        if (idea == null) return NotFound();
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var ownerId)) return Unauthorized();
        if (idea.OwnerId != ownerId) return Forbid();
        var contract = await _db.Contracts.FirstOrDefaultAsync(c => c.ProposalId == id);
        if (contract == null || !(contract.InvestorSignedAt.HasValue && contract.EntrepreneurSignedAt.HasValue)) return BadRequest(new { message = "Contrato não totalmente assinado" });
        var percent = 0.05;
        var fee = proposal.Amount * percent;
        var tx = new Transaction
        {
            ProposalId = id,
            IdeaId = proposal.IdeaId,
            InvestorId = proposal.InvestorId,
            Amount = proposal.Amount,
            EquityPercentage = proposal.EquityPercentage ?? 0,
            SuccessFeePercent = percent,
            SuccessFeeAmount = fee,
            NetAmountToStartup = proposal.Amount - fee,
            Status = "Completed"
        };
        tx.Initialize();
        _db.Transactions.Add(tx);
        proposal.Status = "Accepted";
        proposal.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        var prefsInv = await _db.NotificationPreferences.FirstOrDefaultAsync(x => x.UserId == proposal.InvestorId);
        var allowInv = prefsInv == null || prefsInv.InvestorInterests;
        if (allowInv)
        {
            var n = new Notification { UserId = proposal.InvestorId, Type = "Investment", Title = "Transação concluída", Body = $"Transação concluída em {idea.Name}", RelatedId = tx.Id };
            n.Initialize();
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            var email = await _db.Users.Where(u => u.Id == proposal.InvestorId).Select(u => u.Email).FirstAsync();
            _notif.SendEmail(email, "Transação concluída", $"Sua transação em {idea.Name} foi concluída");
            _notif.SendPush(proposal.InvestorId, "Transação concluída", $"Sua transação em {idea.Name} foi concluída");
        }
        return Ok(tx);
    }

    [Authorize(Roles = "Investor")]
    [HttpGet("my/metrics")]
    public async Task<IActionResult> MyInvestorMetrics()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var investorId)) return Unauthorized();
        var hasPremium = await _db.Subscriptions.AnyAsync(s => s.UserId == investorId && s.Status == "Active");
        if (!hasPremium) return Forbid();
        var proposals = await _db.Proposals.Where(p => p.InvestorId == investorId).ToListAsync();
        var accepted = proposals.Where(p => p.Status == "Accepted").ToList();
        var totalAmount = accepted.Sum(p => p.Amount);
        var avgEquity = accepted.Any() ? accepted.Average(p => p.EquityPercentage ?? 0) : 0;
        return Ok(new { proposals = proposals.Count, accepted = accepted.Count, totalAmount, avgEquity });
    }

    public record CreateProposalDto(Guid IdeaId, string Description, double Amount, double? EquityPercentage, string? Terms);
    public record UpdateStatusDto(string Status);
    public record AddNegotiationMessageDto(string Content);
}