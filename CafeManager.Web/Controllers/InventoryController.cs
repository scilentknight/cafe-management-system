using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class InventoryController : Controller
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [Permission("Inventory.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _inventoryService.GetInventoryAsync(searchString);
        return View(model);
    }

    [Permission("Inventory.Create")]
    public async Task<IActionResult> Create()
    {
        var model = await _inventoryService.PrepareFormViewModelAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Inventory.Create")]
    public async Task<IActionResult> Create(InventoryFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _inventoryService.CreateInventoryAsync(model))
            {
                TempData["SuccessMessage"] = "Inventory item created.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create inventory item.");
        }
        model = await _inventoryService.PrepareFormViewModelAsync(model);
        return View(model);
    }

    [Permission("Inventory.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _inventoryService.GetInventoryByIdAsync(id);
        if (model == null) return NotFound();
        model = await _inventoryService.PrepareFormViewModelAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Inventory.Edit")]
    public async Task<IActionResult> Edit(int id, InventoryFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            if (await _inventoryService.UpdateInventoryAsync(model))
            {
                TempData["SuccessMessage"] = "Inventory item updated.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update inventory item.");
        }
        model = await _inventoryService.PrepareFormViewModelAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Inventory.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        TempData[await _inventoryService.DeleteInventoryAsync(id) ? "SuccessMessage" : "ErrorMessage"] =
            await _inventoryService.DeleteInventoryAsync(id) ? "Inventory item deleted." : "Failed to delete item.";
        return RedirectToAction(nameof(Index));
    }
}
