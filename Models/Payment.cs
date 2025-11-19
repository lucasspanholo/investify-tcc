namespace investify.Models;

public class Payment : BaseModel
{
    public Guid SubscriptionId { get; set; }
    public Guid UserId { get; set; }
    public double Amount { get; set; }
    public string Method { get; set; }
    public string Status { get; set; }
    public string? ReferenceCode { get; set; }
    public DateTime? PaidAt { get; set; }
}