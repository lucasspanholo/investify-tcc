using investify.Models;
using investify.Services.Interfaces;

namespace investify.Services;

public class SendProposalService : ISendProposalService
{
    public async Task<bool> EnviarPropostaAsync(int investidorId, int startupId, decimal valorProposto, decimal percentualSolicitado)
    {
        if (investidorId <= 0 || startupId <= 0)
            return false;
            
        if (valorProposto <= 0 || percentualSolicitado <= 0 || percentualSolicitado > 100)
            return false;

        try
        {
            var proposta = new Proposal()
            {
                InvestidorId = investidorId,
                StartupId = startupId,
                ValorProposto = valorProposto,
                PercentualSolicitado = percentualSolicitado,
                DataProposta = DateTime.Now,
                Status = StatusProposta.Pendente
            };

            // Simular salvamento no banco de dados
            await Task.Delay(100); // Simula operação assíncrona
            
            // await _repository.SaveAsync(proposta);
            
            return true;
        }
        catch
        {
            return false;
        }
    }
}