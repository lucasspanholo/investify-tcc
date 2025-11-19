namespace investify.Models;

public class PitchAttachment : BaseModel
{
    public Guid IdeaId { get; set; }
    public string Title { get; set; }
    public string FilePath { get; set; }
    public string FileType { get; set; }
}