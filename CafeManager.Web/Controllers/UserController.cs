using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class UserController : Controller
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [Permission("Users.View")]
    public async Task<IActionResult> Index(string searchString, int pageIndex = 1)
    {
        ViewData["CurrentFilter"] = searchString;
        int pageSize = 10;

        var model = await _userService.GetUsersAsync(searchString, pageIndex, pageSize);
        return View(model);
    }

    [Permission("Users.Create")]
    public async Task<IActionResult> Create()
    {
        var model = new UserFormViewModel
        {
            AvailableRoles = await _userService.GetActiveRolesSelectListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Users.Create")]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("Password", "Password is required for new users.");
            }
            else
            {
                var result = await _userService.CreateUserAsync(model);
                if (result)
                {
                    TempData["SuccessMessage"] = "User created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Email may already exist or password doesn't meet criteria.");
            }
        }

        model.AvailableRoles = await _userService.GetActiveRolesSelectListAsync();
        return View(model);
    }

    [Permission("Users.Edit")]
    public async Task<IActionResult> Edit(string id)
    {
        if (id == null) return NotFound();

        var model = await _userService.GetUserByIdAsync(id);
        if (model == null) return NotFound();

        model.AvailableRoles = await _userService.GetActiveRolesSelectListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Users.Edit")]
    public async Task<IActionResult> Edit(string id, UserFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _userService.UpdateUserAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "User updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update user. This may be the last user able to administer the system.");
        }

        model.AvailableRoles = await _userService.GetActiveRolesSelectListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Users.Edit")]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        if (id == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
        {
            TempData["ErrorMessage"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userService.ToggleUserStatusAsync(id);
        if (result)
            TempData["SuccessMessage"] = "User status updated.";
        else
            TempData["ErrorMessage"] = "Failed to update status. This may be the last user able to administer the system.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Users.Delete")]
    public async Task<IActionResult> Delete(string id)
    {
        if (id == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
        {
            TempData["ErrorMessage"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userService.DeleteUserAsync(id);
        if (result)
            TempData["SuccessMessage"] = "User deleted successfully.";
        else
            TempData["ErrorMessage"] = "Failed to delete user. This may be the last user able to administer the system.";

        return RedirectToAction(nameof(Index));
    }
}
