using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Enums;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class KitchenService : IKitchenService
{
    private readonly ApplicationDbContext _context;

    public KitchenService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<KitchenOrderListViewModel>> GetActiveKitchenOrdersAsync()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Ready)
            .OrderBy(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(o => new KitchenOrderListViewModel
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            OrderDate = o.OrderDate,
            Status = o.Status,
            Notes = o.Notes,
            Items = o.OrderItems.Select(oi => new KitchenOrderItemViewModel
            {
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                Notes = oi.Notes
            }).ToList()
        });
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return false;

        order.Status = status;
        _context.Orders.Update(order);
        return await _context.SaveChangesAsync() > 0;
    }
}
