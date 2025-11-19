namespace investify.Models;

public class NegotiationMessage : BaseModel
{
    public Guid ProposalId { get; set; }
    public Guid SenderId { get; set; }
    public string Content { get; set; }
}