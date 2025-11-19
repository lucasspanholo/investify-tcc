namespace investify.Models;

public class Transaction : BaseModel
{
    public Guid ProposalId { get; set; }
    public Guid IdeaId { get; set; }
    public Guid InvestorId { get; set; }
    public double Amount { get; set; }
    public double EquityPercentage { get; set; }
    public double SuccessFeePercent { get; set; }
    public double SuccessFeeAmount { get; set; }
    public double NetAmountToStartup { get; set; }
    public string Status { get; set; }
}