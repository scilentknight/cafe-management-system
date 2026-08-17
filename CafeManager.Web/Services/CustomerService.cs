using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _context;

    public CustomerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CustomerListViewModel>> GetCustomersAsync(string? searchString)
    {
        var query = _context.Customers
            .Include(c => c.Reservations)
            .Include(c => c.Orders)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(c => c.Name.Contains(searchString) || 
                                     (c.Email != null && c.Email.Contains(searchString)) ||
                                     (c.Phone != null && c.Phone.Contains(searchString)));
        }

        query = query.OrderBy(c => c.Name);

        var customers = await query.ToListAsync();

        return customers.Select(c => new CustomerListViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            LoyaltyPoints = c.LoyaltyPoints,
            IsActive = c.IsActive,
            ReservationsCount = c.Reservations.Count,
            OrdersCount = c.Orders.Count
        });
    }

    public async Task<CustomerFormViewModel?> GetCustomerByIdAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return null;

        return new CustomerFormViewModel
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address,
            LoyaltyPoints = customer.LoyaltyPoints,
            IsActive = customer.IsActive
        };
    }

    public async Task<bool> CreateCustomerAsync(CustomerFormViewModel model)
    {
        var customer = new Customer
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            Address = model.Address,
            LoyaltyPoints = model.LoyaltyPoints,
            IsActive = model.IsActive
        };

        _context.Customers.Add(customer);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> UpdateCustomerAsync(CustomerFormViewModel model)
    {
        var customer = await _context.Customers.FindAsync(model.Id);
        if (customer == null) return false;

        customer.Name = model.Name;
        customer.Email = model.Email;
        customer.Phone = model.Phone;
        customer.Address = model.Address;
        customer.LoyaltyPoints = model.LoyaltyPoints;
        customer.IsActive = model.IsActive;

        _context.Customers.Update(customer);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Reservations)
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);
            
        if (customer == null) return false;

        if (customer.Reservations.Any() || customer.Orders.Any())
        {
            // Soft delete
            customer.IsDeleted = true;
            _context.Customers.Update(customer);
        }
        else
        {
            _context.Customers.Remove(customer);
        }
        
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<IEnumerable<SelectListItem>> GetCustomersSelectListAsync()
    {
        var customers = await _context.Customers
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return customers.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = $"{c.Name} ({c.Phone ?? c.Email ?? "N/A"})"
        });
    }
}
