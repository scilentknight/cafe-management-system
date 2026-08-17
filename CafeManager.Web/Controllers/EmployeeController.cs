using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [Permission("Employees.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _employeeService.GetEmployeesAsync(searchString);
        return View(model);
    }

    [Permission("Employees.Create")]
    public async Task<IActionResult> Create()
    {
        var model = await _employeeService.PrepareFormViewModelAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Employees.Create")]
    public async Task<IActionResult> Create(EmployeeFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _employeeService.CreateEmployeeAsync(model))
            {
                TempData["SuccessMessage"] = "Employee created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create employee.");
        }
        model = await _employeeService.PrepareFormViewModelAsync(model);
        return View(model);
    }

    [Permission("Employees.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _employeeService.GetEmployeeByIdAsync(id);
        if (model == null) return NotFound();
        model = await _employeeService.PrepareFormViewModelAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Employees.Edit")]
    public async Task<IActionResult> Edit(int id, EmployeeFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            if (await _employeeService.UpdateEmployeeAsync(model))
            {
                TempData["SuccessMessage"] = "Employee updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update employee.");
        }
        model = await _employeeService.PrepareFormViewModelAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Employees.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _employeeService.DeleteEmployeeAsync(id);
        TempData[result ? "SuccessMessage" : "ErrorMessage"] = result ? "Employee deleted." : "Failed to delete employee.";
        return RedirectToAction(nameof(Index));
    }
}
