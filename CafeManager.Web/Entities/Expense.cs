using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CafeManager.Web.Enums;

namespace CafeManager.Web.Entities;

public class Expense : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    public ExpenseCategory Category { get; set; } = ExpenseCategory.Miscellaneous;

    [Required]
    public DateTime Date { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    public string CreatedByUserId { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ReceiptUrl { get; set; }

    // Navigation
    [ForeignKey("CreatedByUserId")]
    public virtual ApplicationUser CreatedBy { get; set; } = null!;
}
