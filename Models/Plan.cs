namespace investify.Models;

public class Plan : BaseModel
{
    public string Name { get; set; }
    public string Audience { get; set; }
    public double Price { get; set; }
    public string Period { get; set; }
}