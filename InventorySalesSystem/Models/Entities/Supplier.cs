using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.Entities;

public class Supplier
{
    public int SupplierId { get; set; }
    public int ShopId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(150)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public Shop? Shop { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
