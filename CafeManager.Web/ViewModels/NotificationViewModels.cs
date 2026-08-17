using System;

namespace CafeManager.Web.ViewModels;

public class NotificationListViewModel
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "Info";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Url { get; set; }
}
