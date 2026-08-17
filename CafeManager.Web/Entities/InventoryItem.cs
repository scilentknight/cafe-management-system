using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManager.Web.Entities;

public class InventoryItem : BaseEntity
{
    public int ProductId { get; set; }

    public int? SupplierId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Quantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = "pcs"; // pcs, kg, liters, etc.

    [Column(TypeName = "decimal(10,2)")]
    public decimal ReorderLevel { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal CostPerUnit { get; set; }

    public DateTime? LastRestocked { get; set; }

    public bool IsLowStock => Quantity <= ReorderLevel;

    // Navigation
    [ForeignKey("ProductId")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SupplierId")]
    public virtual Supplier? Supplier { get; set; }
}
