using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class AttendanceController : Controller
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [Permission("Attendance.View")]
    public async Task<IActionResult> Index(DateTime? date)
    {
        ViewData["SelectedDate"] = (date ?? DateTime.Today).ToString("yyyy-MM-dd");
        var model = await _attendanceService.GetAttendancesAsync(date);
        return View(model);
    }

    [Permission("Attendance.Create")]
    public async Task<IActionResult> Create()
    {
        var model = await _attendanceService.PrepareFormViewModelAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Attendance.Create")]
    public async Task<IActionResult> Create(AttendanceFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _attendanceService.RecordAttendanceAsync(model))
            {
                TempData["SuccessMessage"] = "Attendance recorded.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to record attendance.");
        }
        model = await _attendanceService.PrepareFormViewModelAsync(model);
        return View(model);
    }
}
