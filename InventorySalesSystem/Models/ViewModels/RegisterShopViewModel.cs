using System.ComponentModel.DataAnnotations;
using InventorySalesSystem.Models.Validation;

namespace InventorySalesSystem.Models.ViewModels;

public class RegisterShopViewModel
{
    [Required]
    [StringLength(150)]
    [SafeText]
    [Display(Name = "Shop Name")]
    public string ShopName { get; set; } = string.Empty;

    [StringLength(30)]
    [SafeText]
    [Display(Name = "Shop Phone")]
    public string? ShopPhone { get; set; }

    [StringLength(255)]
    [SafeText]
    [Display(Name = "Shop Address")]
    public string? ShopAddress { get; set; }

    [Required]
    [StringLength(150)]
    [SafeText]
    [Display(Name = "Owner Full Name")]
    public string OwnerFullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    [SafeText]
    [Display(Name = "Owner Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
