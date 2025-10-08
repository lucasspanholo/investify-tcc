using investify.Models;
using investify.Services.Interfaces;

namespace investify.Services;

public class ProposalIterator : IIterator<Proposal>
{
    private readonly List<Proposal> _Proposals;
    private readonly Func<Proposal, bool> _filtro;
    private int _currentIndex = -1;
    
    public ProposalIterator(List<Proposal> Proposals, Func<Proposal, bool> filtro = null)
    {
        _Proposals = Proposals?.Where(filtro ?? (p => true)).ToList() 
                     ?? throw new ArgumentNullException(nameof(Proposals));
        _filtro = filtro;
    }

    public Proposal Current 
    { 
        get 
        { 
            if (_currentIndex >= 0 && _currentIndex < _Proposals.Count)
                return _Proposals[_currentIndex];
            return null;
        } 
    }

    public bool HasNext()
    {
        return _currentIndex + 1 < _Proposals.Count;
    }

    public Proposal Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("Não há mais Proposals");
        
        _currentIndex++;
        return Current;
    }

    public void Reset()
    {
        _currentIndex = -1;
    }
}