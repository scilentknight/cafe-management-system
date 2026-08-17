using System.ComponentModel.DataAnnotations;
using CafeManager.Web.Enums;

namespace CafeManager.Web.ViewModels;

public class KitchenOrderListViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public string? Notes { get; set; }
    public List<KitchenOrderItemViewModel> Items { get; set; } = new List<KitchenOrderItemViewModel>();
}

public class KitchenOrderItemViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Notes { get; set; }
}
