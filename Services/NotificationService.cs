using investify.Services.Interfaces;

namespace investify.Services;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;
    
    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
        _logger.LogInformation("NotificationService criado");
    }
    
    public void SendEmail(string to, string subject, string body)
    {
        _logger.LogInformation("Email para {To} - {Subject}: {Body}", to, subject, body);
    }
    
    public void SendPush(Guid userId, string title, string body)
    {
        _logger.LogInformation("Push para {UserId} - {Title}: {Body}", userId, title, body);
    }
}