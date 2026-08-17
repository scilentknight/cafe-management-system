using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CafeManager.Web.Enums;

namespace CafeManager.Web.Entities;

public class KitchenOrder : BaseEntity
{
    public int OrderId { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public int Priority { get; set; } = 0; // Higher = more urgent

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    // Navigation
    [ForeignKey("OrderId")]
    public virtual Order Order { get; set; } = null!;
}
