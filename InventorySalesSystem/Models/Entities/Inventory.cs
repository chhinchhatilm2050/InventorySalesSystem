namespace InventorySalesSystem.Models.Entities;

public class Inventory
{
    public int InventoryId { get; set; }
    public int ShopId { get; set; }
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public int QuantityOnHand { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Shop? Shop { get; set; }
    public Product? Product { get; set; }
    public Warehouse? Warehouse { get; set; }
}
