using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;
    public NotificationService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<NotificationListViewModel>> GetNotificationsForUserAsync(string userId)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationListViewModel
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                Url = n.Url
            }).ToListAsync();
    }

    public async Task<bool> MarkAsReadAsync(long id, string userId)
    {
        var n = await _context.Notifications.FirstOrDefaultAsync(x => x.Id == (int)id && x.UserId == userId);
        if (n == null) return false;
        n.IsRead = true;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> MarkAllReadAsync(string userId)
    {
        var items = await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var item in items) item.IsRead = true;
        return await _context.SaveChangesAsync() >= 0;
    }
}
