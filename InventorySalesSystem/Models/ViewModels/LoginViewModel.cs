using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.ViewModels;

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
