using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class RoleController : Controller
{
    private readonly IRoleService _roleService;
    private readonly IPermissionService _permissionService;

    public RoleController(IRoleService roleService, IPermissionService permissionService)
    {
        _roleService = roleService;
        _permissionService = permissionService;
    }

    [Permission("Roles.View")]
    public async Task<IActionResult> Index(string searchString, int pageIndex = 1)
    {
        ViewData["CurrentFilter"] = searchString;
        int pageSize = 10;

        var model = await _roleService.GetRolesAsync(searchString, pageIndex, pageSize);
        return View(model);
    }

    [Permission("Roles.Create")]
    public IActionResult Create()
    {
        return View(new RoleFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Roles.Create")]
    public async Task<IActionResult> Create(RoleFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _roleService.CreateRoleAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Role created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Role already exists or could not be created.");
        }
        return View(model);
    }

    [Permission("Roles.Edit")]
    public async Task<IActionResult> Edit(string id)
    {
        if (id == null) return NotFound();

        var model = await _roleService.GetRoleByIdAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Roles.Edit")]
    public async Task<IActionResult> Edit(string id, RoleFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _roleService.UpdateRoleAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Role updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update role. It may be the last role able to administer the system.");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Roles.Delete")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _roleService.DeleteRoleAsync(id);
        if (result)
            TempData["SuccessMessage"] = "Role deleted successfully.";
        else
            TempData["ErrorMessage"] = "Failed to delete role. It may have users assigned, or be the last role able to administer the system.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Roles.Edit")]
    public async Task<IActionResult> ToggleActive(string id)
    {
        var result = await _roleService.ToggleRoleActiveAsync(id);
        if (result)
            TempData["SuccessMessage"] = "Role status updated.";
        else
            TempData["ErrorMessage"] = "Failed to update role status. It may be the last role able to administer the system.";

        return RedirectToAction(nameof(Index));
    }

    [Permission("Roles.Edit")]
    public async Task<IActionResult> Permissions(string id)
    {
        var model = await _permissionService.GetRolePermissionMatrixAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Roles.Edit")]
    public async Task<IActionResult> Permissions(string id, List<int> permissionIds)
    {
        var result = await _permissionService.AssignPermissionsToRoleAsync(id, permissionIds ?? new List<int>());
        if (result)
        {
            TempData["SuccessMessage"] = "Role permissions updated successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to update permissions. This role may be the last one able to administer the system — it must keep Roles.Edit, Roles.Delete, Permissions.Edit and Users.Edit.";
        }

        return RedirectToAction(nameof(Permissions), new { id });
    }
}
