using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class CustomerController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [Permission("Customers.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _customerService.GetCustomersAsync(searchString);
        return View(model);
    }

    [Permission("Customers.Create")]
    public IActionResult Create()
    {
        return View(new CustomerFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Customers.Create")]
    public async Task<IActionResult> Create(CustomerFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _customerService.CreateCustomerAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Customer created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create customer.");
        }
        return View(model);
    }

    [Permission("Customers.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _customerService.GetCustomerByIdAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Customers.Edit")]
    public async Task<IActionResult> Edit(int id, CustomerFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _customerService.UpdateCustomerAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Customer updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update customer.");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Customers.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _customerService.DeleteCustomerAsync(id);
        if (result)
            TempData["SuccessMessage"] = "Customer deleted successfully.";
        else
            TempData["ErrorMessage"] = "Failed to delete customer.";

        return RedirectToAction(nameof(Index));
    }
}
