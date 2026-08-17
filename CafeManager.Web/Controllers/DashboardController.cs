using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.Controllers;

/// <summary>
/// Dashboard controller — accessible to all authenticated users.
/// Content varies by role (handled in the view).
/// </summary>
public class DashboardController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IDashboardService _dashboardService;

    public DashboardController(UserManager<ApplicationUser> userManager, IDashboardService dashboardService)
    {
        _userManager = userManager;
        _dashboardService = dashboardService;
    }

    [Permission("Dashboard.View")]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Home");

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Staff";

        var model = await _dashboardService.GetDashboardDataAsync(user.Id, role);

        return View(model);
    }
}
