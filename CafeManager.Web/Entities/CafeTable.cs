using System.ComponentModel.DataAnnotations;
using CafeManager.Web.Enums;

namespace CafeManager.Web.Entities;

public class CafeTable : BaseEntity
{
    [Required]
    [StringLength(20)]
    public string TableNumber { get; set; } = string.Empty;

    [Range(1, 50)]
    public int Capacity { get; set; }

    public TableStatus Status { get; set; } = TableStatus.Available;

    [StringLength(100)]
    public string? Location { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
