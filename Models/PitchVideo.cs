namespace investify.Models;

public class PitchVideo : BaseModel
{
    public Guid IdeaId { get; set; }
    public string Title { get; set; }
    public string FilePath { get; set; }
}