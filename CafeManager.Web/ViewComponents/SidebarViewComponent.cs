using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.ViewComponents;

/// <summary>
/// Renders the sidebar navigation filtered by the current user's effective
/// permissions (merged across all of their roles), not by role name.
/// </summary>
public class SidebarViewComponent : ViewComponent
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPermissionService _permissionService;

    public SidebarViewComponent(UserManager<ApplicationUser> userManager, IPermissionService permissionService)
    {
        _userManager = userManager;
        _permissionService = permissionService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var allowed = user != null
            ? await _permissionService.GetUserPermissionsAsync(user.Id)
            : new HashSet<string>();

        var menuItems = BuildMenu(allowed);

        return View(menuItems);
    }

    private List<SidebarMenuItem> BuildMenu(HashSet<string> allowed)
    {
        var allItems = new List<SidebarMenuItem>
        {
            new("Dashboard", "bi-speedometer2", "/Dashboard", "Dashboard.View"),

            new("User Management", "bi-people", null, null, new List<SidebarMenuItem>
            {
                new("Users", "bi-person", "/User", "Users.View"),
                new("Roles", "bi-shield-lock", "/Role", "Roles.View"),
                new("Permissions", "bi-key", "/Permission", "Permissions.View"),
            }),

            new("Menu Management", "bi-book", null, null, new List<SidebarMenuItem>
            {
                new("Categories", "bi-grid", "/Category", "Categories.View"),
                new("Products", "bi-cup-hot", "/Product", "Products.View"),
            }),

            new("Table Management", "bi-layout-split", "/Table", "Tables.View"),

            new("Orders", "bi-receipt", "/Order", "Orders.View"),
            new("Kitchen", "bi-fire", "/Kitchen", "Kitchen.View"),
            new("POS", "bi-cash-stack", "/Pos", "Pos.Access"),
            new("Reservations", "bi-calendar-check", "/Reservation", "Reservations.View"),
            new("Customers", "bi-person-hearts", "/Customer", "Customers.View"),

            new("Inventory", "bi-box-seam", "/Inventory", "Inventory.View"),
            new("Suppliers", "bi-truck", "/Supplier", "Suppliers.View"),

            new("Employees", "bi-person-badge", "/Employee", "Employees.View"),
            new("Attendance", "bi-clock-history", "/Attendance", "Attendance.View"),

            new("Expenses", "bi-wallet2", "/Expense", "Expenses.View"),
            new("Sales", "bi-graph-up-arrow", "/Sales", "Sales.View"),

            new("Reports", "bi-file-earmark-bar-graph", "/Reports", "Reports.View"),
            new("Analytics", "bi-bar-chart-line", "/Analytics", "Analytics.View"),

            new("Notifications", "bi-bell", "/Notification", "Notifications.View"),
            new("Feedback", "bi-chat-square-text", "/Feedback", "Feedback.View"),
            new("Coupons", "bi-ticket-perforated", "/Coupon", "Coupons.View"),

            new("Settings", "bi-gear", "/Settings", "Settings.View"),
            new("Audit Logs", "bi-journal-text", "/AuditLog", "AuditLogs.View"),
        };

        var filtered = new List<SidebarMenuItem>();
        foreach (var item in allItems)
        {
            if (item.Children != null && item.Children.Count > 0)
            {
                // Group headers (e.g. "User Management") aren't permissions
                // themselves — show them only if at least one child survives.
                var filteredChildren = item.Children
                    .Where(c => c.PermissionKey != null && allowed.Contains(c.PermissionKey))
                    .ToList();

                if (filteredChildren.Count > 0)
                {
                    filtered.Add(item with { Children = filteredChildren });
                }
            }
            else if (item.PermissionKey != null && allowed.Contains(item.PermissionKey))
            {
                filtered.Add(item);
            }
        }

        return filtered;
    }
}

/// <summary>
/// Represents a single sidebar navigation item. PermissionKey is the
/// permission name required to see it; null for group headers whose
/// visibility is instead derived from their children.
/// </summary>
public record SidebarMenuItem(
    string Title,
    string Icon,
    string? Url,
    string? PermissionKey,
    List<SidebarMenuItem>? Children = null);
