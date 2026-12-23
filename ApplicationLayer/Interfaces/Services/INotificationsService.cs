using ApplicationLayer.Helpers;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface INotificationsService
    {
        Task<IEnumerable<Notification>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<ProcessResult> CreateNotification(int? rawMaterialID, int? productID, int notificationType);
        Task<Notification> GetNotification(int notificationID);
        Task<ProcessResult> GetNotifications();
        Task<ProcessResult> MarkNotificationAsRead(int notificationID);
        Task<ProcessResult> MarkUnreadedNotificationsAsRead();
    }
}