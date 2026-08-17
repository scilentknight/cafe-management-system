using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class PermissionController : Controller
{
    private readonly IPermissionService _permissionService;

    public PermissionController(
        IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }


    // ==========================================
    // GET: /Permission
    // ==========================================

    [Permission("Permissions.View")]
    public async Task<IActionResult> Index(
        string? searchString)
    {
        ViewData["CurrentFilter"] = searchString;

        var permissions =
            await _permissionService.GetPermissionsAsync(searchString);

        return View(permissions);
    }


    // ==========================================
    // GET: /Permission/Create
    // ==========================================

    [Permission("Permissions.Create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Modules = await _permissionService.GetDistinctModulesAsync();
        return View(new PermissionFormViewModel { IsActive = true });
    }


    // ==========================================
    // POST: /Permission/Create
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Permissions.Create")]
    public async Task<IActionResult> Create(
        PermissionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Modules = await _permissionService.GetDistinctModulesAsync();
            return View(model);
        }

        var result =
            await _permissionService.CreatePermissionAsync(model);

        if (result)
        {
            TempData["SuccessMessage"] =
                "Permission created successfully.";

            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(
            "Name",
            "A permission with this name already exists.");

        ViewBag.Modules = await _permissionService.GetDistinctModulesAsync();
        return View(model);
    }


    // ==========================================
    // GET: /Permission/Edit/5
    // ==========================================

    [Permission("Permissions.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model =
            await _permissionService.GetPermissionByIdAsync(id);

        if (model == null)
        {
            return NotFound();
        }

        ViewBag.Modules = await _permissionService.GetDistinctModulesAsync();
        return View(model);
    }


    // ==========================================
    // POST: /Permission/Edit/5
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Permissions.Edit")]
    public async Task<IActionResult> Edit(
        int id,
        PermissionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Modules = await _permissionService.GetDistinctModulesAsync();
            return View(model);
        }

        var result =
            await _permissionService.UpdatePermissionAsync(
                id,
                model);

        if (result)
        {
            TempData["SuccessMessage"] =
                "Permission updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(
            "Name",
            "Permission was not found, the name already exists, or this permission is required by the last role able to administer the system.");

        ViewBag.Modules = await _permissionService.GetDistinctModulesAsync();
        return View(model);
    }


    // ==========================================
    // POST: /Permission/Delete/5
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Permissions.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result =
            await _permissionService.DeletePermissionAsync(id);

        if (result)
        {
            TempData["SuccessMessage"] =
                "Permission deleted successfully.";
        }
        else
        {
            TempData["ErrorMessage"] =
                "Permission could not be deleted. It may be required by the last role able to administer the system.";
        }

        return RedirectToAction(nameof(Index));
    }


    // ==========================================
    // POST: /Permission/ToggleActive/5
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Permissions.Edit")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var result = await _permissionService.TogglePermissionActiveAsync(id);

        if (result)
        {
            TempData["SuccessMessage"] = "Permission status updated.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to update permission status. It may be required by the last role able to administer the system.";
        }

        return RedirectToAction(nameof(Index));
    }
}
