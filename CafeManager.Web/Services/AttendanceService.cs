using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _context;

    public AttendanceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AttendanceListViewModel>> GetAttendancesAsync(DateTime? date)
    {
        var targetDate = date ?? DateTime.Today;
        var list = await _context.Attendances
            .Include(a => a.Employee)
            .ThenInclude(e => e.User)
            .Where(a => a.Date.Date == targetDate.Date)
            .OrderBy(a => a.Employee.User.FirstName)
            .ToListAsync();

        return list.Select(a => new AttendanceListViewModel
        {
            Id = a.Id,
            EmployeeName = $"{a.Employee.User.FirstName} {a.Employee.User.LastName}",
            Date = a.Date,
            CheckIn = a.CheckIn,
            CheckOut = a.CheckOut,
            Status = a.Status,
            Notes = a.Notes
        });
    }

    public async Task<AttendanceFormViewModel> PrepareFormViewModelAsync(AttendanceFormViewModel? existing = null)
    {
        var model = existing ?? new AttendanceFormViewModel();

        var employees = await _context.Employees
            .Include(e => e.User)
            .Where(e => e.IsActive)
            .OrderBy(e => e.User.FirstName)
            .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = $"{e.User.FirstName} {e.User.LastName}" })
            .ToListAsync();

        model.AvailableEmployees = employees;
        return model;
    }

    public async Task<bool> RecordAttendanceAsync(AttendanceFormViewModel model)
    {
        var entity = new Attendance
        {
            EmployeeId = model.EmployeeId,
            Date = model.Date,
            CheckIn = model.CheckIn,
            CheckOut = model.CheckOut,
            Status = model.Status,
            Notes = model.Notes
        };

        _context.Attendances.Add(entity);
        return await _context.SaveChangesAsync() > 0;
    }
}
