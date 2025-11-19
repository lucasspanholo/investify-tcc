namespace investify.Models;

public class PitchResponse : BaseModel
{
    public Guid IdeaId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid InvestorId { get; set; }
    public string AnswerText { get; set; }
}