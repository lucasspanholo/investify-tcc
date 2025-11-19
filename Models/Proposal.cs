using System.Collections.Generic;
namespace investify.Models;

public class Proposal : BaseModel
{
    public string Description { get; set; }
    public double Amount { get; set; }
    public double? EquityPercentage { get; set; }
    public string? Terms { get; set; }
    public Guid IdeaId { get; set; }
    public Guid InvestorId { get; set; }
    public string Status { get; set; }
    public Idea Idea { get; set; }
    public User Investor { get; set; }
    public ICollection<NegotiationMessage> NegotiationMessages { get; set; }
    public Contract Contract { get; set; }
    public Transaction Transaction { get; set; }
}