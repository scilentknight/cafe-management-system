using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.Entities;

public class Customer : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    public int LoyaltyPoints { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    // Navigation
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
