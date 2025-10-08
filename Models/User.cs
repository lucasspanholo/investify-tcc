namespace investify.Models;
public class User : BaseModel
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public bool IsEmailVerified { get; set; }
    public string Password { get; set; }
    public decimal CapitalDisponivel { get; set; }
    public List<AreaInteresse> AreasInteresse { get; set; } = new();
    
    protected override void ValidateRequiredFields()
    {
        if (string.IsNullOrEmpty(Name))
            throw new ArgumentException("Nome é obrigatório");
            
        if (string.IsNullOrEmpty(Email))
            throw new ArgumentException("Email é obrigatório");
            
        if (!IsValidEmail(Email))
            throw new ArgumentException("Email inválido");
    }
    
    protected override void SetDefaultValues()
    {
        Role = Role ?? "User";           
        IsEmailVerified = false;         
    }
    
    protected override void ValidateUpdate()
    {
        if (string.IsNullOrEmpty(Name))
            throw new ArgumentException("Nome não pode ser vazio na atualização");
    }
    
    protected override void ApplyBusinessRules()
    {
        if (Role == "Admin" && !IsEmailVerified)
        {
            throw new InvalidOperationException("Administradores devem ter email verificado");
        }
    }
    
    private readonly ILogger<User> _logger;
    
    // public User(ILogger<User> logger = null)
    // {
    //     _logger = logger;
    // }
    
    protected override void OnInitialized()
    {
        _logger?.LogInformation("Usuário {UserName} foi inicializado com ID: {UserId}", Name, Id);
    }
    
    protected override void OnUpdated(DateTime previousUpdateTime)
    {
        _logger?.LogInformation("Usuário {UserName} atualizado. Última atualização: {PreviousUpdateTime}", 
            Name, previousUpdateTime);    }
    
    private bool IsValidEmail(string email)
    {
        return email.Contains("@") && email.Contains(".");
    }
}