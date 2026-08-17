using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class TableService : ITableService
{
    private readonly ApplicationDbContext _context;

    public TableService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TableListViewModel>> GetTablesAsync(string? searchString)
    {
        var query = _context.CafeTables.AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(t => t.TableNumber.Contains(searchString) || 
                                     (t.Location != null && t.Location.Contains(searchString)));
        }

        query = query.OrderBy(t => t.TableNumber);

        var tables = await query.ToListAsync();

        return tables.Select(t => new TableListViewModel
        {
            Id = t.Id,
            TableNumber = t.TableNumber,
            Capacity = t.Capacity,
            Status = t.Status,
            Location = t.Location,
            IsActive = t.IsActive
        });
    }

    public async Task<TableFormViewModel?> GetTableByIdAsync(int id)
    {
        var table = await _context.CafeTables.FindAsync(id);
        if (table == null) return null;

        return new TableFormViewModel
        {
            Id = table.Id,
            TableNumber = table.TableNumber,
            Capacity = table.Capacity,
            Status = table.Status,
            Location = table.Location,
            IsActive = table.IsActive
        };
    }

    public async Task<bool> CreateTableAsync(TableFormViewModel model)
    {
        // Check for duplicate table number
        var exists = await _context.CafeTables.AnyAsync(t => t.TableNumber == model.TableNumber && !t.IsDeleted);
        if (exists) return false;

        var table = new CafeTable
        {
            TableNumber = model.TableNumber,
            Capacity = model.Capacity,
            Status = model.Status,
            Location = model.Location,
            IsActive = model.IsActive
        };

        _context.CafeTables.Add(table);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> UpdateTableAsync(TableFormViewModel model)
    {
        var table = await _context.CafeTables.FindAsync(model.Id);
        if (table == null) return false;

        // Check for duplicate table number (excluding self)
        var exists = await _context.CafeTables.AnyAsync(t => t.TableNumber == model.TableNumber && t.Id != model.Id && !t.IsDeleted);
        if (exists) return false;

        table.TableNumber = model.TableNumber;
        table.Capacity = model.Capacity;
        table.Status = model.Status;
        table.Location = model.Location;
        table.IsActive = model.IsActive;

        _context.CafeTables.Update(table);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteTableAsync(int id)
    {
        var table = await _context.CafeTables
            .Include(t => t.Orders)
            .Include(t => t.Reservations)
            .FirstOrDefaultAsync(t => t.Id == id);
            
        if (table == null) return false;

        if (table.Orders.Any() || table.Reservations.Any())
        {
            // Soft delete
            table.IsDeleted = true;
            _context.CafeTables.Update(table);
        }
        else
        {
            _context.CafeTables.Remove(table);
        }
        
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<IEnumerable<SelectListItem>> GetTablesSelectListAsync()
    {
        var tables = await _context.CafeTables
            .Where(t => t.IsActive)
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        return tables.Select(t => new SelectListItem
        {
            Value = t.Id.ToString(),
            Text = $"{t.TableNumber} (Capacity: {t.Capacity})"
        });
    }
}
