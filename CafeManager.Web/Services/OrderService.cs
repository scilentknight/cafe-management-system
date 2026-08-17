using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Enums;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderListViewModel>> GetOrdersAsync(string? searchString)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Table)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(o => o.OrderNumber.Contains(searchString) || 
                                     (o.Customer != null && o.Customer.Name.Contains(searchString)));
        }

        query = query.OrderByDescending(o => o.OrderDate);

        var orders = await query.ToListAsync();

        return orders.Select(o => new OrderListViewModel
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            CustomerName = o.Customer?.Name,
            TableNumber = o.Table?.TableNumber,
            Total = o.Total,
            Status = o.Status,
            IsPaid = o.IsPaid,
            OrderDate = o.OrderDate
        });
    }

    public async Task<OrderDetailsViewModel?> GetOrderDetailsAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return null;

        return new OrderDetailsViewModel
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerName = order.Customer?.Name,
            TableNumber = order.Table?.TableNumber,
            StaffName = $"{order.User.FirstName} {order.User.LastName}",
            SubTotal = order.SubTotal,
            Tax = order.Tax,
            Discount = order.Discount,
            Total = order.Total,
            Status = order.Status,
            PaymentMethod = order.PaymentMethod,
            IsPaid = order.IsPaid,
            Notes = order.Notes,
            OrderDate = order.OrderDate,
            Items = order.OrderItems.Select(oi => new OrderItemViewModel
            {
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                Total = oi.Total,
                Notes = oi.Notes
            }).ToList()
        };
    }

    public async Task<OrderEditViewModel?> GetOrderForEditAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return null;

        return new OrderEditViewModel
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            PaymentMethod = order.PaymentMethod,
            IsPaid = order.IsPaid
        };
    }

    public async Task<bool> UpdateOrderAsync(OrderEditViewModel model)
    {
        var order = await _context.Orders.FindAsync(model.Id);
        if (order == null) return false;

        order.Status = model.Status;
        order.PaymentMethod = model.PaymentMethod;
        order.IsPaid = model.IsPaid;

        if (order.Status == OrderStatus.Completed && order.IsPaid && order.TableId.HasValue)
        {
            var table = await _context.CafeTables.FindAsync(order.TableId.Value);
            if (table != null) table.Status = TableStatus.Available;
        }

        _context.Orders.Update(order);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<PosViewModel> GetPosDataAsync()
    {
        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .Include(c => c.Products.Where(p => p.IsAvailable))
            .OrderBy(c => c.Name)
            .ToListAsync();

        var customers = await _context.Customers
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();

        var tables = await _context.CafeTables
            .Where(t => t.IsActive && t.Status == TableStatus.Available)
            .OrderBy(t => t.TableNumber)
            .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.TableNumber })
            .ToListAsync();

        return new PosViewModel
        {
            Categories = categories.Select(c => new PosCategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Products = c.Products.Select(p => new PosProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl
                }).ToList()
            }).ToList(),
            Customers = customers,
            Tables = tables
        };
    }

    public async Task<string?> SubmitPosOrderAsync(PosSubmitOrderModel model, string userId)
    {
        if (model.Items == null || !model.Items.Any()) return null;

        var orderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        decimal subTotal = 0;
        
        var orderItems = new List<OrderItem>();
        
        foreach (var item in model.Items)
        {
            // Never trust client-supplied quantity or product availability:
            // skip anything invalid rather than letting it corrupt the total.
            if (item.Quantity <= 0) continue;

            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null && product.IsAvailable)
            {
                var itemTotal = product.Price * item.Quantity;
                subTotal += itemTotal;

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    Total = itemTotal,
                    Notes = item.Notes
                });
            }
        }

        if (orderItems.Count == 0) return null;

        // Simplistic tax calculation (e.g. 10%)
        decimal taxRate = 0.10m;
        decimal tax = subTotal * taxRate;

        // Never trust a client-supplied discount: clamp to [0, subtotal]
        // so a negative or inflated value can't manipulate the total.
        decimal discount = Math.Clamp(model.Discount, 0m, subTotal);
        decimal total = subTotal + tax - discount;

        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerId = model.CustomerId,
            TableId = model.TableId,
            UserId = userId,
            SubTotal = subTotal,
            Tax = tax,
            Discount = discount,
            Total = total,
            Status = model.IsPaid ? OrderStatus.Completed : OrderStatus.Pending,
            PaymentMethod = model.PaymentMethod,
            IsPaid = model.IsPaid,
            Notes = model.Notes,
            OrderDate = DateTime.UtcNow,
            OrderItems = orderItems
        };

        _context.Orders.Add(order);

        // Update table status if table selected
        if (model.TableId.HasValue && !model.IsPaid)
        {
            var table = await _context.CafeTables.FindAsync(model.TableId.Value);
            if (table != null) table.Status = TableStatus.Occupied;
        }

        await _context.SaveChangesAsync();
        return orderNumber;
    }
}
