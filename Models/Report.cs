namespace investify.Models;

public class Report : BaseModel
{
    public Guid ReporterId { get; set; }
    public string TargetType { get; set; }
    public Guid TargetId { get; set; }
    public string Reason { get; set; }
    public string Status { get; set; }
    public string? Notes { get; set; }
}