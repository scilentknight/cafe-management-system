using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class ExpenseController : Controller
{
    private readonly IExpenseService _expenseService;

    public ExpenseController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    [Permission("Expenses.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _expenseService.GetExpensesAsync(searchString);
        return View(model);
    }

    [Permission("Expenses.Create")]
    public IActionResult Create() => View(new ExpenseFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Expenses.Create")]
    public async Task<IActionResult> Create(ExpenseFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            if (await _expenseService.CreateExpenseAsync(model, userId))
            {
                TempData["SuccessMessage"] = "Expense added successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to add expense.");
        }
        return View(model);
    }

    [Permission("Expenses.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _expenseService.GetExpenseByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Expenses.Edit")]
    public async Task<IActionResult> Edit(int id, ExpenseFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            if (await _expenseService.UpdateExpenseAsync(model))
            {
                TempData["SuccessMessage"] = "Expense updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update expense.");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Expenses.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _expenseService.DeleteExpenseAsync(id);
        TempData[result ? "SuccessMessage" : "ErrorMessage"] = result ? "Expense deleted." : "Failed to delete expense.";
        return RedirectToAction(nameof(Index));
    }
}
