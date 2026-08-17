using System.Collections.Generic;

namespace CafeManager.Web.ViewModels;

public class SalesViewModel
{
    public decimal TodayRevenue { get; set; }
    public decimal WeekRevenue { get; set; }
    public decimal MonthRevenue { get; set; }
    public int TodayOrders { get; set; }
    public int MonthOrders { get; set; }
    public List<SalesDailyViewModel> DailySales { get; set; } = new();
    public List<SalesTopProductViewModel> TopProducts { get; set; } = new();
}

public class SalesDailyViewModel
{
    public string Date { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class SalesTopProductViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}
