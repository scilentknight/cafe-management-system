using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.Entities;

/// <summary>
/// Base entity with audit fields inherited by all domain entities.
/// </summary>
public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; } = false;
}
