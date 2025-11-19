namespace investify.Models;

public class Notification : BaseModel
{
    public Guid UserId { get; set; }
    public string Type { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public Guid? RelatedId { get; set; }
    public DateTime? ReadAt { get; set; }
}