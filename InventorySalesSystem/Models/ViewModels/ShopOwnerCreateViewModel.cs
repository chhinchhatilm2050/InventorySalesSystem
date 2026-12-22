using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.ViewModels;

public class ShopOwnerCreateViewModel
{
    [StringLength(150)]
    [Display(Name = "Owner Full Name")]
    public string? FullName { get; set; }

    [EmailAddress]
    [StringLength(150)]
    [Display(Name = "Owner Email")]
    public string? Email { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100)]
    [Display(Name = "Owner Password")]
    public string? Password { get; set; }
}
