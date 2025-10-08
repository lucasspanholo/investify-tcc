namespace investify.Models;

public class Startup : BaseModel
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal ValorSolicitado { get; set; }
    public decimal PercentualEquity { get; set; }
    public string VideoPitchUrl { get; set; }
    public DateTime DataSubmissao { get; set; }
    public StatusStartup Status { get; set; }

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