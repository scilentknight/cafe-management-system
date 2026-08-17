using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManager.Web.Entities;

public class AuditLog
{
    [Key]
    public long Id { get; set; }

    public string? UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string Action { get; set; } = string.Empty; // Create, Update, Delete, Login, Logout

    [Required]
    [StringLength(100)]
    public string Entity { get; set; } = string.Empty;

    [StringLength(50)]
    public string? EntityId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [StringLength(50)]
    public string? IpAddress { get; set; }

    [StringLength(300)]
    public string? UserAgent { get; set; }

    // Navigation
    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }
}
