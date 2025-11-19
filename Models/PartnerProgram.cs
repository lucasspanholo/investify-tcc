namespace investify.Models;

public class PartnerProgram : BaseModel
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string OrganizationName { get; set; }
    public string Type { get; set; }
    public Guid OwnerId { get; set; }
    public ICollection<IdeaProgram> IdeaPrograms { get; set; }
}