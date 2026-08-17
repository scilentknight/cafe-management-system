using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManager.Web.Entities;

public class Notification : BaseEntity
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Message { get; set; } = string.Empty;

    [StringLength(50)]
    public string Type { get; set; } = "Info"; // Info, Warning, Success, Error

    public bool IsRead { get; set; } = false;

    [StringLength(300)]
    public string? Url { get; set; }

    // Navigation
    [ForeignKey("UserId")]
    public virtual ApplicationUser User { get; set; } = null!;
}
