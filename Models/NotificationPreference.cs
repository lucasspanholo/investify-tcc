namespace investify.Models;

public class NotificationPreference : BaseModel
{
    public Guid UserId { get; set; }
    public bool PrivateMessages { get; set; }
    public bool InvestorInterests { get; set; }
    public bool Meetings { get; set; }
}