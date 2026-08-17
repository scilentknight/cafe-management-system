using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class ExpenseService : IExpenseService
{
    private readonly ApplicationDbContext _context;

    public ExpenseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ExpenseListViewModel>> GetExpensesAsync(string? searchString)
    {
        var query = _context.Expenses.Include(e => e.CreatedBy).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(e => e.Title.Contains(searchString) ||
                                     (e.Description != null && e.Description.Contains(searchString)));
        }

        return await query.OrderByDescending(e => e.Date)
            .Select(e => new ExpenseListViewModel
            {
                Id = e.Id,
                Title = e.Title,
                Amount = e.Amount,
                Category = e.Category,
                Date = e.Date,
                CreatedByName = $"{e.CreatedBy.FirstName} {e.CreatedBy.LastName}"
            }).ToListAsync();
    }

    public async Task<ExpenseFormViewModel?> GetExpenseByIdAsync(int id)
    {
        var e = await _context.Expenses.FindAsync(id);
        if (e == null) return null;

        return new ExpenseFormViewModel
        {
            Id = e.Id,
            Title = e.Title,
            Amount = e.Amount,
            Category = e.Category,
            Date = e.Date,
            Description = e.Description
        };
    }

    public async Task<bool> CreateExpenseAsync(ExpenseFormViewModel model, string userId)
    {
        var entity = new Expense
        {
            Title = model.Title,
            Amount = model.Amount,
            Category = model.Category,
            Date = model.Date,
            Description = model.Description,
            CreatedByUserId = userId
        };

        _context.Expenses.Add(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateExpenseAsync(ExpenseFormViewModel model)
    {
        var entity = await _context.Expenses.FindAsync(model.Id);
        if (entity == null) return false;

        entity.Title = model.Title;
        entity.Amount = model.Amount;
        entity.Category = model.Category;
        entity.Date = model.Date;
        entity.Description = model.Description;

        _context.Expenses.Update(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteExpenseAsync(int id)
    {
        var entity = await _context.Expenses.FindAsync(id);
        if (entity == null) return false;

        entity.IsDeleted = true;
        return await _context.SaveChangesAsync() > 0;
    }
}
