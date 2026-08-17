using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _context;

    public EmployeeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EmployeeListViewModel>> GetEmployeesAsync(string? searchString)
    {
        var query = _context.Employees.Include(e => e.User).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(e => (e.User.FirstName + " " + e.User.LastName).Contains(searchString) ||
                                     (e.User.Email != null && e.User.Email.Contains(searchString)) ||
                                     (e.Department != null && e.Department.Contains(searchString)) ||
                                     (e.Position != null && e.Position.Contains(searchString)));
        }

        return await query.OrderBy(e => e.User.FirstName)
            .Select(e => new EmployeeListViewModel
            {
                Id = e.Id,
                FullName = $"{e.User.FirstName} {e.User.LastName}",
                Email = e.User.Email ?? string.Empty,
                Department = e.Department,
                Position = e.Position,
                HireDate = e.HireDate,
                Salary = e.Salary,
                IsActive = e.IsActive
            }).ToListAsync();
    }

    public async Task<EmployeeFormViewModel?> GetEmployeeByIdAsync(int id)
    {
        var e = await _context.Employees.FindAsync(id);
        if (e == null) return null;

        return new EmployeeFormViewModel
        {
            Id = e.Id,
            UserId = e.UserId,
            Department = e.Department,
            Position = e.Position,
            HireDate = e.HireDate,
            Salary = e.Salary,
            IsActive = e.IsActive,
            Notes = e.Notes
        };
    }

    public async Task<EmployeeFormViewModel> PrepareFormViewModelAsync(EmployeeFormViewModel? existing = null)
    {
        var model = existing ?? new EmployeeFormViewModel();

        var users = await _context.Users
            .Where(u => u.IsActive)
            .OrderBy(u => u.FirstName)
            .Select(u => new SelectListItem { Value = u.Id, Text = $"{u.FirstName} {u.LastName} ({u.Email})" })
            .ToListAsync();

        model.AvailableUsers = users;
        return model;
    }

    public async Task<bool> CreateEmployeeAsync(EmployeeFormViewModel model)
    {
        var entity = new Employee
        {
            UserId = model.UserId,
            Department = model.Department,
            Position = model.Position,
            HireDate = model.HireDate,
            Salary = model.Salary,
            IsActive = model.IsActive,
            Notes = model.Notes
        };

        _context.Employees.Add(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateEmployeeAsync(EmployeeFormViewModel model)
    {
        var entity = await _context.Employees.FindAsync(model.Id);
        if (entity == null) return false;

        entity.UserId = model.UserId;
        entity.Department = model.Department;
        entity.Position = model.Position;
        entity.HireDate = model.HireDate;
        entity.Salary = model.Salary;
        entity.IsActive = model.IsActive;
        entity.Notes = model.Notes;

        _context.Employees.Update(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        var entity = await _context.Employees.FindAsync(id);
        if (entity == null) return false;

        entity.IsDeleted = true;
        return await _context.SaveChangesAsync() > 0;
    }
}
