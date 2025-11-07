using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface INotificationService
    {
        Task<Notification> CreateNotificationAsync(int userId, string notificationType, string title, string message, string relatedEntityType = null, int? relatedEntityId = null, string actionUrl = null, string priority = "medium");
        Task<List<Notification>> GetNotificationsForUserAsync(int userId, bool includeRead = false);
        Task<Notification> GetNotificationByIdAsync(int notificationId, int userId);
        Task<bool> MarkNotificationAsReadAsync(int notificationId, int userId);
        Task<int> GetUnreadNotificationsCountAsync(int userId);
    }
}