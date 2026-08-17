using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.ViewModels;

public class InventoryListViewModel
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SupplierName { get; set; }
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal ReorderLevel { get; set; }
    public bool IsLowStock { get; set; }
}

public class InventoryFormViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Product")]
    public int ProductId { get; set; }

    [Display(Name = "Supplier (Optional)")]
    public int? SupplierId { get; set; }

    [Required]
    [Range(0, 1000000, ErrorMessage = "Quantity cannot be negative.")]
    public decimal Quantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = "pcs";

    [Required]
    [Range(0, 1000000, ErrorMessage = "Reorder level cannot be negative.")]
    [Display(Name = "Reorder Level")]
    public decimal ReorderLevel { get; set; }

    [Required]
    [Range(0, 1000000, ErrorMessage = "Cost per unit cannot be negative.")]
    [Display(Name = "Cost Per Unit")]
    public decimal CostPerUnit { get; set; }

    // Dropdowns
    public IEnumerable<SelectListItem>? AvailableProducts { get; set; }
    public IEnumerable<SelectListItem>? AvailableSuppliers { get; set; }
}
