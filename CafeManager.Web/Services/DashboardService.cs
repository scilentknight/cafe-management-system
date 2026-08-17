using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Enums;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync(string userId, string userRole)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        // Fetch User Info
        var user = await _context.Users.FindAsync(userId);
        var fullName = user != null ? user.FullName : "Unknown";

        // Today's Orders
        var todaysOrders = await _context.Orders
            .Include(o => o.Customer)
            .Where(o => o.CreatedAt >= today && o.CreatedAt < tomorrow)
            .ToListAsync();

        var todaySales = todaysOrders.Where(o => o.Status == OrderStatus.Completed).Sum(o => o.Total);
        var pendingOrdersCount = todaysOrders.Count(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing);
        var completedOrdersCount = todaysOrders.Count(o => o.Status == OrderStatus.Completed);
        var cancelledOrdersCount = todaysOrders.Count(o => o.Status == OrderStatus.Cancelled);

        // Tables Status
        var tables = await _context.CafeTables.ToListAsync();
        var availableTables = tables.Count(t => t.Status == TableStatus.Available);
        var occupiedTables = tables.Count(t => t.Status == TableStatus.Occupied);

        // General Stats
        var customersToday = todaysOrders.Select(o => o.CustomerId).Distinct().Count();
        
        // Count staff clocked in today
        var staffOnline = await _context.Attendances
            .Where(a => a.Date == today && a.CheckOut == null)
            .CountAsync();

        var inventoryAlerts = await _context.InventoryItems
            .Where(i => i.Quantity <= i.ReorderLevel)
            .CountAsync();

        // Weekly Sales (Last 7 days)
        var sevenDaysAgo = today.AddDays(-6);
        var last7DaysOrders = await _context.Orders
            .Where(o => o.CreatedAt >= sevenDaysAgo && o.Status == OrderStatus.Completed)
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new { Date = g.Key, Total = g.Sum(o => o.Total) })
            .ToListAsync();

        var dailySalesLabels = new List<string>();
        var dailySalesData = new List<decimal>();

        for (int i = 0; i < 7; i++)
        {
            var date = sevenDaysAgo.AddDays(i);
            dailySalesLabels.Add(date.ToString("ddd"));
            var dailyTotal = last7DaysOrders.FirstOrDefault(x => x.Date == date)?.Total ?? 0;
            dailySalesData.Add(dailyTotal);
        }

        // Recent Orders
        var recentOrders = todaysOrders
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .Select(o => new RecentOrderItem
            {
                OrderNumber = o.OrderNumber,
                CustomerName = o.Customer?.Name ?? "Walk-in",
                Total = o.Total,
                Status = o.Status.ToString(),
                Date = o.CreatedAt
            }).ToList();

        // Top Products
        var topProducts = await _context.OrderItems
            .Include(oi => oi.Product)
            .Include(oi => oi.Order)
            .Where(oi => oi.Order.Status == OrderStatus.Completed)
            .GroupBy(oi => oi.Product)
            .Select(g => new TopProductItem
            {
                Name = g.Key.Name,
                OrderCount = g.Sum(oi => oi.Quantity),
                Revenue = g.Sum(oi => oi.Total)
            })
            .OrderByDescending(x => x.OrderCount)
            .Take(5)
            .ToListAsync();

        return new DashboardViewModel
        {
            UserFullName = fullName,
            UserRole = userRole,
            TodaySales = todaySales,
            TodayOrders = todaysOrders.Count,
            Revenue = todaySales, // Keeping it same as TodaySales for simplicity; in a real app, Revenue might mean lifetime or month-to-date
            PendingOrders = pendingOrdersCount,
            CompletedOrders = completedOrdersCount,
            CancelledOrders = cancelledOrdersCount,
            AvailableTables = availableTables,
            OccupiedTables = occupiedTables,
            CustomersToday = customersToday,
            StaffOnline = staffOnline,
            InventoryAlerts = inventoryAlerts,
            DailySalesLabels = dailySalesLabels,
            DailySalesData = dailySalesData,
            WeeklySalesLabels = new List<string> { "Week 1", "Week 2", "Week 3", "Week 4" }, // Placeholder for now
            WeeklySalesData = new List<decimal> { 1200, 1500, 1100, todaySales }, // Placeholder for now
            RecentOrders = recentOrders,
            TopProducts = topProducts
        };
    }
}
