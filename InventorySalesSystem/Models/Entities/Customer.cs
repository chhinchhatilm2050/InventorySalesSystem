using System.ComponentModel.DataAnnotations;
using InventorySalesSystem.Models.Validation;

namespace InventorySalesSystem.Models.Entities;

public class Customer
{
    public int CustomerId { get; set; }
    public int ShopId { get; set; }

    [Required]
    [StringLength(150)]
    [SafeText]
    public string FullName { get; set; } = string.Empty;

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
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
