namespace investify.Services.Interfaces;

public interface INotificationService
{
    void SendEmail(string to, string subject, string body);
    void SendPush(Guid userId, string title, string body);
}