namespace investify.Models;

public class PitchQuestion : BaseModel
{
    public Guid IdeaId { get; set; }
    public string Text { get; set; }
    public string? OptionsJson { get; set; }
}