using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class TableController : Controller
{
    private readonly ITableService _tableService;

    public TableController(ITableService tableService)
    {
        _tableService = tableService;
    }

    [Permission("Tables.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _tableService.GetTablesAsync(searchString);
        return View(model);
    }

    [Permission("Tables.Create")]
    public IActionResult Create()
    {
        return View(new TableFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Tables.Create")]
    public async Task<IActionResult> Create(TableFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _tableService.CreateTableAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Table created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create table. Table number might already exist.");
        }
        return View(model);
    }

    [Permission("Tables.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _tableService.GetTableByIdAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Tables.Edit")]
    public async Task<IActionResult> Edit(int id, TableFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _tableService.UpdateTableAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Table updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update table. Table number might already exist.");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Tables.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tableService.DeleteTableAsync(id);
        if (result)
            TempData["SuccessMessage"] = "Table deleted successfully.";
        else
            TempData["ErrorMessage"] = "Failed to delete table.";

        return RedirectToAction(nameof(Index));
    }
}
