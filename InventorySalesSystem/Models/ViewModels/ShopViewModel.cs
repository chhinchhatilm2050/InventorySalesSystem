using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.ViewModels;

public class ShopViewModel
{
    public int ShopId { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public int UserCount { get; set; }
}
