using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class ReservationController : Controller
{
    private readonly IReservationService _reservationService;
    private readonly ICustomerService _customerService;
    private readonly ITableService _tableService;

    public ReservationController(IReservationService reservationService, ICustomerService customerService, ITableService tableService)
    {
        _reservationService = reservationService;
        _customerService = customerService;
        _tableService = tableService;
    }

    [Permission("Reservations.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _reservationService.GetReservationsAsync(searchString);
        return View(model);
    }

    [Permission("Reservations.Create")]
    public async Task<IActionResult> Create()
    {
        var model = new ReservationFormViewModel
        {
            AvailableCustomers = await _customerService.GetCustomersSelectListAsync(),
            AvailableTables = await _tableService.GetTablesSelectListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Reservations.Create")]
    public async Task<IActionResult> Create(ReservationFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _reservationService.CreateReservationAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Reservation created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create reservation.");
        }
        
        model.AvailableCustomers = await _customerService.GetCustomersSelectListAsync();
        model.AvailableTables = await _tableService.GetTablesSelectListAsync();
        return View(model);
    }

    [Permission("Reservations.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _reservationService.GetReservationByIdAsync(id);
        if (model == null) return NotFound();

        model.AvailableCustomers = await _customerService.GetCustomersSelectListAsync();
        model.AvailableTables = await _tableService.GetTablesSelectListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Reservations.Edit")]
    public async Task<IActionResult> Edit(int id, ReservationFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _reservationService.UpdateReservationAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Reservation updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update reservation.");
        }

        model.AvailableCustomers = await _customerService.GetCustomersSelectListAsync();
        model.AvailableTables = await _tableService.GetTablesSelectListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Reservations.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _reservationService.DeleteReservationAsync(id);
        if (result)
            TempData["SuccessMessage"] = "Reservation deleted successfully.";
        else
            TempData["ErrorMessage"] = "Failed to delete reservation.";

        return RedirectToAction(nameof(Index));
    }
}
