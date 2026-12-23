using System.ComponentModel.DataAnnotations;
using InventorySalesSystem.Models.Validation;

namespace InventorySalesSystem.Models.Entities;

public class Warehouse
{
    public int WarehouseId { get; set; }
    public int ShopId { get; set; }

    [Required]
    [StringLength(30)]
    [SafeText]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    [SafeText]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    [SafeText]
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;

    public Shop? Shop { get; set; }
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
