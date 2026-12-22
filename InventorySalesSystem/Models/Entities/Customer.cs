using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.Entities;

public class Customer
{
    public int CustomerId { get; set; }
    public int ShopId { get; set; }

    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(150)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public Shop? Shop { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
