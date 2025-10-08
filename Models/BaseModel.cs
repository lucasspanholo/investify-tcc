namespace investify.Models;

public abstract class BaseModel
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // TEMPLATE METHOD
    public void Initialize()
    {
        // Etapas comuns
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
        
        // Etapas específicas
        ValidateRequiredFields();
        SetDefaultValues();
        ApplyBusinessRules();
        
        OnInitialized();
        
    }
    
    // Método concreto para atualização
    public void Update()
    {
        // Template method para atualizações
        var oldUpdatedAt = UpdatedAt;
        UpdatedAt = DateTime.Now;
        
        ValidateUpdate();          // Abstrato
        ApplyUpdateRules();        // Virtual
        OnUpdated(oldUpdatedAt);   // Hook
    }

    // Métodos abstratos 
    protected abstract void ValidateRequiredFields();
    protected abstract void SetDefaultValues();
    protected abstract void ValidateUpdate();
    
    // Métodos virtuais
    protected virtual void ApplyBusinessRules()
    {
    }
    protected virtual void ApplyUpdateRules()
    {
    }
    
    protected virtual void OnInitialized()
    {
    }
    
    protected virtual void OnUpdated(DateTime previousUpdateTime)
    {
    }
}
