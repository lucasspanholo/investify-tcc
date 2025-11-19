namespace investify.Models;

public class Meeting : BaseModel
{
    public Guid IdeaId { get; set; }
    public Guid? ProposalId { get; set; }
    public Guid InvestorId { get; set; }
    public Guid EntrepreneurId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Title { get; set; }
    public string? Location { get; set; }
    public string Status { get; set; }
}