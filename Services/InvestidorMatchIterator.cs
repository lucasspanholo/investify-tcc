using investify.Models;
using investify.Services.Interfaces;

namespace investify.Services;

public class InvestidorMatchIterator : IIterator<User>
{
    private readonly List<User> _investidores;
    private readonly Startup _startup;
    private int _currentIndex = -1;
    
    public InvestidorMatchIterator(List<User> investidores, Startup startup)
    {
        _startup = startup ?? throw new ArgumentNullException(nameof(startup));
        
        // Filtra investidores com base no perfil da startup
        _investidores = investidores?.Where(i => 
                                i.CapitalDisponivel >= startup.ValorSolicitado * 0.1m && // Pelo menos 10% do valor
                                i.AreasInteresse.Any() // Tem áreas de interesse definidas
                        ).OrderByDescending(i => i.CapitalDisponivel).ToList() 
                        ?? throw new ArgumentNullException(nameof(investidores));
    }

    public User Current 
    { 
        get 
        { 
            if (_currentIndex >= 0 && _currentIndex < _investidores.Count)
                return _investidores[_currentIndex];
            return null;
        } 
    }

    public bool HasNext()
    {
        return _currentIndex + 1 < _investidores.Count;
    }

    public User Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("Não há mais investidores compatíveis");
        
        _currentIndex++;
        return Current;
    }

    public void Reset()
    {
        _currentIndex = -1;
    }
}