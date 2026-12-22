namespace InventorySalesSystem.Models.Entities;

public class InventoryMovement
{
    public int InventoryMovementId { get; set; }
    public int ShopId { get; set; }
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public int QuantityDelta { get; set; }
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Shop? Shop { get; set; }
    public Product? Product { get; set; }
    public Warehouse? Warehouse { get; set; }
}
