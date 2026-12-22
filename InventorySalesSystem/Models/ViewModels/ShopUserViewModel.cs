using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.ViewModels;

public class ShopUserViewModel
{
    public int UserId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a shop.")]
    public int ShopId { get; set; }

    [Required]
    [StringLength(150)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required]
    [StringLength(30)]
    public string Role { get; set; } = "ShopOwner";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
