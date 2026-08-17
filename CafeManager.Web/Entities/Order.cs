using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CafeManager.Web.Enums;

namespace CafeManager.Web.Entities;

public class Order : BaseEntity
{
    [Required]
    [StringLength(20)]
    public string OrderNumber { get; set; } = string.Empty;

    public int? CustomerId { get; set; }

    public int? TableId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty; // Staff who created the order

    [Column(TypeName = "decimal(10,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Tax { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    public bool IsPaid { get; set; } = false;

    public int? CouponId { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [ForeignKey("TableId")]
    public virtual CafeTable? Table { get; set; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser User { get; set; } = null!;

    [ForeignKey("CouponId")]
    public virtual Coupon? Coupon { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
