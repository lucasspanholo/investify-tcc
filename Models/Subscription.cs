namespace investify.Models;

public class Subscription : BaseModel
{
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public string Status { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
}