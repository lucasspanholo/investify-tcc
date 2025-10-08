namespace investify.Models;

public class Proposal : BaseModel
{
    public string Description { get; set; }
    public double Amount { get; set; }    
    public int InvestidorId { get; set; }
    public int StartupId { get; set; }
    public decimal ValorProposto { get; set; }
    public decimal PercentualSolicitado { get; set; }
    public DateTime DataProposta { get; set; }
    public StatusProposta Status { get; set; }
    
    protected override void ValidateRequiredFields()
    {
        throw new NotImplementedException();
    }

    protected override void SetDefaultValues()
    {
        throw new NotImplementedException();
    }

    protected override void ValidateUpdate()
    {
        throw new NotImplementedException();
    }
}