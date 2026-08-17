using System.ComponentModel.DataAnnotations;
using CafeManager.Web.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.ViewModels;

public class OrderListViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public string? TableNumber { get; set; }
    public decimal Total { get; set; }
    public OrderStatus Status { get; set; }
    public bool IsPaid { get; set; }
    public DateTime OrderDate { get; set; }
}

public class OrderDetailsViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public string? TableNumber { get; set; }
    public string StaffName { get; set; } = string.Empty;
    
    public decimal SubTotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    
    public OrderStatus Status { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public bool IsPaid { get; set; }
    
    public string? Notes { get; set; }
    public DateTime OrderDate { get; set; }
    
    public List<OrderItemViewModel> Items { get; set; } = new List<OrderItemViewModel>();
}

public class OrderItemViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
    public string? Notes { get; set; }
}

public class OrderEditViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    
    [Display(Name = "Status")]
    public OrderStatus Status { get; set; }
    
    [Display(Name = "Payment Method")]
    public PaymentMethod PaymentMethod { get; set; }
    
    [Display(Name = "Is Paid")]
    public bool IsPaid { get; set; }
}

// Models for POS

public class PosViewModel
{
    public IEnumerable<PosCategoryViewModel> Categories { get; set; } = new List<PosCategoryViewModel>();
    public IEnumerable<SelectListItem> Customers { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Tables { get; set; } = new List<SelectListItem>();
}

public class PosCategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<PosProductViewModel> Products { get; set; } = new List<PosProductViewModel>();
}

public class PosProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
}

public class PosSubmitOrderModel
{
    public int? CustomerId { get; set; }
    public int? TableId { get; set; }
    public decimal Discount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public bool IsPaid { get; set; }
    public string? Notes { get; set; }
    public List<PosSubmitItemModel> Items { get; set; } = new List<PosSubmitItemModel>();
}

public class PosSubmitItemModel
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Notes { get; set; }
}
