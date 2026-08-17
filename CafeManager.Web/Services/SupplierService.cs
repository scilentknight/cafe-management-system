using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class SupplierService : ISupplierService
{
    private readonly ApplicationDbContext _context;

    public SupplierService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SupplierListViewModel>> GetSuppliersAsync(string? searchString)
    {
        var query = _context.Suppliers.AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(s => s.Name.Contains(searchString) ||
                                     (s.ContactPerson != null && s.ContactPerson.Contains(searchString)));
        }

        return await query.OrderBy(s => s.Name)
            .Select(s => new SupplierListViewModel
            {
                Id = s.Id,
                Name = s.Name,
                ContactPerson = s.ContactPerson,
                Phone = s.Phone,
                IsActive = s.IsActive
            }).ToListAsync();
    }

    public async Task<SupplierFormViewModel?> GetSupplierByIdAsync(int id)
    {
        var s = await _context.Suppliers.FindAsync(id);
        if (s == null) return null;

        return new SupplierFormViewModel
        {
            Id = s.Id, Name = s.Name, ContactPerson = s.ContactPerson,
            Email = s.Email, Phone = s.Phone, Address = s.Address, IsActive = s.IsActive
        };
    }

    public async Task<bool> CreateSupplierAsync(SupplierFormViewModel model)
    {
        var entity = new Supplier
        {
            Name = model.Name, ContactPerson = model.ContactPerson,
            Email = model.Email, Phone = model.Phone, Address = model.Address, IsActive = model.IsActive
        };
        _context.Suppliers.Add(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateSupplierAsync(SupplierFormViewModel model)
    {
        var entity = await _context.Suppliers.FindAsync(model.Id);
        if (entity == null) return false;

        entity.Name = model.Name; entity.ContactPerson = model.ContactPerson;
        entity.Email = model.Email; entity.Phone = model.Phone;
        entity.Address = model.Address; entity.IsActive = model.IsActive;

        _context.Suppliers.Update(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteSupplierAsync(int id)
    {
        var entity = await _context.Suppliers.Include(s => s.InventoryItems).FirstOrDefaultAsync(s => s.Id == id);
        if (entity == null) return false;

        if (entity.InventoryItems.Any())
            entity.IsDeleted = true;
        else
            _context.Suppliers.Remove(entity);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<SelectListItem>> GetSuppliersSelectListAsync()
    {
        return await _context.Suppliers.Where(s => s.IsActive).OrderBy(s => s.Name)
            .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToListAsync();
    }
}
