using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class SalesService : ISalesService
{
    private readonly ApplicationDbContext _context;
    public SalesService(ApplicationDbContext context) => _context = context;

    public async Task<SalesViewModel> GetSalesSummaryAsync()
    {
        var now = DateTime.UtcNow;
        var todayStart = now.Date;
        var weekStart = todayStart.AddDays(-(int)todayStart.DayOfWeek);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        var completedOrders = _context.Orders.Where(o => o.IsPaid);

        var todayRevenue = await completedOrders
            .Where(o => o.OrderDate >= todayStart)
            .SumAsync(o => (decimal?)o.Total) ?? 0;

        var weekRevenue = await completedOrders
            .Where(o => o.OrderDate >= weekStart)
            .SumAsync(o => (decimal?)o.Total) ?? 0;

        var monthRevenue = await completedOrders
            .Where(o => o.OrderDate >= monthStart)
            .SumAsync(o => (decimal?)o.Total) ?? 0;

        var todayOrders = await completedOrders.CountAsync(o => o.OrderDate >= todayStart);
        var monthOrders = await completedOrders.CountAsync(o => o.OrderDate >= monthStart);

        // Last 7 days daily sales
        var daily = new List<SalesDailyViewModel>();
        for (int i = 6; i >= 0; i--)
        {
            var dayStart = todayStart.AddDays(-i);
            var dayEnd = dayStart.AddDays(1);
            var dayRevenue = await completedOrders
                .Where(o => o.OrderDate >= dayStart && o.OrderDate < dayEnd)
                .SumAsync(o => (decimal?)o.Total) ?? 0;
            var dayCount = await completedOrders
                .CountAsync(o => o.OrderDate >= dayStart && o.OrderDate < dayEnd);

            daily.Add(new SalesDailyViewModel
            {
                Date = dayStart.ToString("MMM dd"),
                Revenue = dayRevenue,
                OrderCount = dayCount
            });
        }

        // Top products this month
        var topProducts = await _context.OrderItems
            .Include(oi => oi.Product)
            .Include(oi => oi.Order)
            .Where(oi => oi.Order.OrderDate >= monthStart && oi.Order.IsPaid)
            .GroupBy(oi => oi.Product.Name)
            .Select(g => new SalesTopProductViewModel
            {
                ProductName = g.Key,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.Total)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(10)
            .ToListAsync();

        return new SalesViewModel
        {
            TodayRevenue = todayRevenue,
            WeekRevenue = weekRevenue,
            MonthRevenue = monthRevenue,
            TodayOrders = todayOrders,
            MonthOrders = monthOrders,
            DailySales = daily,
            TopProducts = topProducts
        };
    }
}
