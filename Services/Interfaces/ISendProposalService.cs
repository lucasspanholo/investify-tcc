namespace investify.Services.Interfaces;

public interface ISendProposalService
{
    Task<bool> EnviarPropostaAsync(int investidorId, int startupId, decimal valorProposto,
        decimal percentualSolicitado);
}