using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManager.Web.Entities;

public class Reservation : BaseEntity
{
    public int CustomerId { get; set; }

    public int TableId { get; set; }

    [Required]
    public DateTime ReservationDate { get; set; }

    [Required]
    public TimeSpan ReservationTime { get; set; }

    [Range(1, 50)]
    public int PartySize { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Completed

    [StringLength(500)]
    public string? Notes { get; set; }

    // Navigation
    [ForeignKey("CustomerId")]
    public virtual Customer Customer { get; set; } = null!;

    [ForeignKey("TableId")]
    public virtual CafeTable Table { get; set; } = null!;
}
