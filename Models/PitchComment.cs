namespace investify.Models;

public class PitchComment : BaseModel
{
    public Guid IdeaId { get; set; }
    public Guid InvestorId { get; set; }
    public string Content { get; set; }
}