using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.ViewModels;

public class CustomerListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int LoyaltyPoints { get; set; }
    public bool IsActive { get; set; }
    public int ReservationsCount { get; set; }
    public int OrdersCount { get; set; }
}

public class CustomerFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    [Display(Name = "Loyalty Points")]
    public int LoyaltyPoints { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
