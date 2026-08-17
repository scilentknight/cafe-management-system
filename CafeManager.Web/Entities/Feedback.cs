using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManager.Web.Entities;

public class Feedback : BaseEntity
{
    public int? CustomerId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public bool IsResolved { get; set; } = false;

    [StringLength(500)]
    public string? Response { get; set; }

    // Navigation
    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }
}
