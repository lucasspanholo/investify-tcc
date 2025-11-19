using System.Collections.Generic;
namespace investify.Models;

public class Idea : BaseModel
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string? Sector { get; set; }
    public string? Stage { get; set; }
    public string? SiteUrl { get; set; }
    public string? LinkedinUrl { get; set; }
    public Guid OwnerId { get; set; }
    public User Owner { get; set; }
    public string ApprovalStatus { get; set; }
    public ICollection<Proposal> Proposals { get; set; }
    public ICollection<PitchVideo> PitchVideos { get; set; }
    public ICollection<PitchAttachment> PitchAttachments { get; set; }
    public ICollection<PitchQuestion> PitchQuestions { get; set; }
    public ICollection<PitchComment> PitchComments { get; set; }
    public ICollection<IdeaProgram> IdeaPrograms { get; set; }
}