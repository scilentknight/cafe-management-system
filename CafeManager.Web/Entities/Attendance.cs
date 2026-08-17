using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CafeManager.Web.Enums;

namespace CafeManager.Web.Entities;

public class Attendance : BaseEntity
{
    public int EmployeeId { get; set; }

    [Required]
    public DateTime Date { get; set; }

    public TimeSpan? CheckIn { get; set; }

    public TimeSpan? CheckOut { get; set; }

    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

    [StringLength(300)]
    public string? Notes { get; set; }

    // Navigation
    [ForeignKey("EmployeeId")]
    public virtual Employee Employee { get; set; } = null!;
}
