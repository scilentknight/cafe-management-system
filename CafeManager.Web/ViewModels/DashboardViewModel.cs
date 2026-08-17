namespace CafeManager.Web.ViewModels;

/// <summary>
/// Dashboard data container rendered on the main dashboard page.
/// Will be populated with real data from DashboardService in Phase 2.
/// </summary>
public class DashboardViewModel
{
    // Summary cards
    public decimal TodaySales { get; set; }
    public int TodayOrders { get; set; }
    public decimal Revenue { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int AvailableTables { get; set; }
    public int OccupiedTables { get; set; }
    public int CustomersToday { get; set; }
    public int StaffOnline { get; set; }
    public int InventoryAlerts { get; set; }

    // Chart data (JSON-serializable lists)
    public List<decimal> DailySalesData { get; set; } = new();
    public List<string> DailySalesLabels { get; set; } = new();
    public List<decimal> WeeklySalesData { get; set; } = new();
    public List<string> WeeklySalesLabels { get; set; } = new();

    // Recent items
    public List<RecentOrderItem> RecentOrders { get; set; } = new();
    public List<TopProductItem> TopProducts { get; set; } = new();

    // Current user info
    public string UserFullName { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
}

public class RecentOrderItem
{
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = "Walk-in";
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}

public class TopProductItem
{
    public string Name { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}
