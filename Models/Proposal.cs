namespace investify.Models;

public class Proposal : BaseModel
{
    public string Description { get; set; }
    public double Amount { get; set; }
}