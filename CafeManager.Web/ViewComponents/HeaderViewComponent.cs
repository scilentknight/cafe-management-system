using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Entities;
using CafeManager.Web.Data;
using CafeManager.Web.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeManager.Web.ViewComponents;

/// <summary>
/// Renders the top header bar with user info and notification count.
/// </summary>
public class HeaderViewComponent : ViewComponent
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IPermissionService _permissionService;

    public HeaderViewComponent(UserManager<ApplicationUser> userManager, ApplicationDbContext context, IPermissionService permissionService)
    {
        _userManager = userManager;
        _context = context;
        _permissionService = permissionService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var roles = user != null ? await _userManager.GetRolesAsync(user) : new List<string>();

        var unreadNotifications = 0;
        var canViewSettings = false;
        if (user != null)
        {
            unreadNotifications = await _context.Notifications
                .Where(n => n.UserId == user.Id && !n.IsRead)
                .CountAsync();

            canViewSettings = await _permissionService.HasPermissionAsync(user.Id, "Settings.View");
        }

        var model = new HeaderViewModel
        {
            FullName = user?.FullName ?? "Guest",
            Email = user?.Email ?? "",
            AvatarUrl = user?.AvatarUrl,
            Role = roles.Count > 0 ? string.Join(", ", roles) : "No Role",
            UnreadNotifications = unreadNotifications,
            CanViewSettings = canViewSettings
        };

        return View(model);
    }
}

public class HeaderViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string Role { get; set; } = string.Empty;
    public int UnreadNotifications { get; set; }
    public bool CanViewSettings { get; set; }
}
