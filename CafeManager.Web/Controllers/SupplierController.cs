using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class SupplierController : Controller
{
    private readonly ISupplierService _supplierService;

    public SupplierController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [Permission("Suppliers.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _supplierService.GetSuppliersAsync(searchString);
        return View(model);
    }

    [Permission("Suppliers.Create")]
    public IActionResult Create() => View(new SupplierFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Suppliers.Create")]
    public async Task<IActionResult> Create(SupplierFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _supplierService.CreateSupplierAsync(model))
            {
                TempData["SuccessMessage"] = "Supplier created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create supplier.");
        }
        return View(model);
    }

    [Permission("Suppliers.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _supplierService.GetSupplierByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Suppliers.Edit")]
    public async Task<IActionResult> Edit(int id, SupplierFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            if (await _supplierService.UpdateSupplierAsync(model))
            {
                TempData["SuccessMessage"] = "Supplier updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update supplier.");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Suppliers.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        TempData[await _supplierService.DeleteSupplierAsync(id) ? "SuccessMessage" : "ErrorMessage"] =
            await _supplierService.DeleteSupplierAsync(id) ? "Supplier deleted." : "Failed to delete supplier.";
        return RedirectToAction(nameof(Index));
    }
}
