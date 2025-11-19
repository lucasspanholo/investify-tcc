namespace investify.Models;

public class Contract : BaseModel
{
    public Guid ProposalId { get; set; }
    public string DocumentPath { get; set; }
    public string Status { get; set; }
    public DateTime? InvestorSignedAt { get; set; }
    public DateTime? EntrepreneurSignedAt { get; set; }
}