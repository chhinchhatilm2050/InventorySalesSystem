using System.ComponentModel.DataAnnotations;
using InventorySalesSystem.Models.Validation;

namespace InventorySalesSystem.Models.Entities;

public class Supplier
{
    public int SupplierId { get; set; }
    public int ShopId { get; set; }

    [Required]
    [StringLength(100)]
    [SafeText]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    [SafeText]
    public string? Phone { get; set; }

    [StringLength(150)]
    [EmailAddress]
    [SafeText]
    public string? Email { get; set; }

    [StringLength(255)]
    [SafeText]
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public Shop? Shop { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
