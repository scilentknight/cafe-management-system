using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManager.Web.Entities;

public class Coupon : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string DiscountType { get; set; } = "Percentage"; // Percentage, Fixed

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal DiscountValue { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal MinOrderAmount { get; set; } = 0;

    [Column(TypeName = "decimal(10,2)")]
    public decimal? MaxDiscount { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public int UsageLimit { get; set; } = 0; // 0 = unlimited

    public int UsedCount { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    public bool IsValid => IsActive && DateTime.UtcNow >= ValidFrom && DateTime.UtcNow <= ValidTo
                           && (UsageLimit == 0 || UsedCount < UsageLimit);
}
