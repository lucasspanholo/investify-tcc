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
    
    public void SendNotification(string message)
    {
        _logger.LogInformation("Enviando notificação: {Message}", message);
    }
}