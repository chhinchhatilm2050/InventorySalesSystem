using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.Entities;

public class Warehouse
{
    public int WarehouseId { get; set; }
    public int ShopId { get; set; }

    [Required]
    [StringLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;

    public Shop? Shop { get; set; }
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
