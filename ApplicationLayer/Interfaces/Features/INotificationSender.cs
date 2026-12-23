using DomainLayer.Models;

namespace ApplicationLayer.Interfaces.Features
{
    public interface INotificationSender
    {
        Task SendToUsers(IEnumerable<string> userIDs, Notification notification);
    }
}