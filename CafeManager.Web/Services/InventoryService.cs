using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class InventoryService : IInventoryService
{
    private readonly ApplicationDbContext _context;

    public InventoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<InventoryListViewModel>> GetInventoryAsync(string? searchString)
    {
        var query = _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Supplier)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(i => i.Product.Name.Contains(searchString) ||
                                     (i.Supplier != null && i.Supplier.Name.Contains(searchString)));
        }

        return await query.OrderBy(i => i.Product.Name)
            .Select(i => new InventoryListViewModel
            {
                Id = i.Id,
                ProductName = i.Product.Name,
                SupplierName = i.Supplier != null ? i.Supplier.Name : null,
                Quantity = i.Quantity,
                Unit = i.Unit,
                ReorderLevel = i.ReorderLevel,
                IsLowStock = i.Quantity <= i.ReorderLevel
            }).ToListAsync();
    }

    public async Task<InventoryFormViewModel?> GetInventoryByIdAsync(int id)
    {
        var i = await _context.InventoryItems.FindAsync(id);
        if (i == null) return null;

        return new InventoryFormViewModel
        {
            Id = i.Id, ProductId = i.ProductId, SupplierId = i.SupplierId,
            Quantity = i.Quantity, Unit = i.Unit, ReorderLevel = i.ReorderLevel, CostPerUnit = i.CostPerUnit
        };
    }

    public async Task<InventoryFormViewModel> PrepareFormViewModelAsync(InventoryFormViewModel? existing = null)
    {
        var model = existing ?? new InventoryFormViewModel();

        model.AvailableProducts = await _context.Products.Where(p => p.IsAvailable)
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name }).ToListAsync();

        model.AvailableSuppliers = await _context.Suppliers.Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToListAsync();

        return model;
    }

    public async Task<bool> CreateInventoryAsync(InventoryFormViewModel model)
    {
        var entity = new InventoryItem
        {
            ProductId = model.ProductId, SupplierId = model.SupplierId,
            Quantity = model.Quantity, Unit = model.Unit,
            ReorderLevel = model.ReorderLevel, CostPerUnit = model.CostPerUnit,
            LastRestocked = DateTime.UtcNow
        };
        _context.InventoryItems.Add(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateInventoryAsync(InventoryFormViewModel model)
    {
        var entity = await _context.InventoryItems.FindAsync(model.Id);
        if (entity == null) return false;

        entity.ProductId = model.ProductId; entity.SupplierId = model.SupplierId;
        entity.Quantity = model.Quantity; entity.Unit = model.Unit;
        entity.ReorderLevel = model.ReorderLevel; entity.CostPerUnit = model.CostPerUnit;
        entity.LastRestocked = DateTime.UtcNow;

        _context.InventoryItems.Update(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteInventoryAsync(int id)
    {
        var entity = await _context.InventoryItems.FindAsync(id);
        if (entity == null) return false;

        entity.IsDeleted = true;
        return await _context.SaveChangesAsync() > 0;
    }
}
