using System.Collections.Generic;
using System.Threading.Tasks;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface INotificationService
{
    Task<IEnumerable<NotificationListViewModel>> GetNotificationsForUserAsync(string userId);
    Task<bool> MarkAsReadAsync(long id, string userId);
    Task<bool> MarkAllReadAsync(string userId);
}
