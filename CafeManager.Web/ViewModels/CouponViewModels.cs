using System;
using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.ViewModels;

public class CouponListViewModel
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public bool IsActive { get; set; }
    public int UsedCount { get; set; }
    public int UsageLimit { get; set; }
}

public class CouponFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Discount Type")]
    public string DiscountType { get; set; } = "Percentage";

    [Required]
    [Display(Name = "Discount Value")]
    [Range(0.01, 100000)]
    public decimal DiscountValue { get; set; }

    [Display(Name = "Min. Order Amount")]
    [Range(0, 1000000, ErrorMessage = "Minimum order amount cannot be negative.")]
    public decimal MinOrderAmount { get; set; } = 0;

    [Display(Name = "Max Discount")]
    [Range(0, 1000000, ErrorMessage = "Max discount cannot be negative.")]
    public decimal? MaxDiscount { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Valid From")]
    public DateTime ValidFrom { get; set; } = DateTime.Today;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Valid To")]
    public DateTime ValidTo { get; set; } = DateTime.Today.AddMonths(1);

    [Display(Name = "Usage Limit (0 = unlimited)")]
    [Range(0, int.MaxValue, ErrorMessage = "Usage limit cannot be negative.")]
    public int UsageLimit { get; set; } = 0;

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
