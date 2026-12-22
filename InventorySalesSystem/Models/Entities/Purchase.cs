namespace InventorySalesSystem.Models.Entities;

public class Purchase
{
    public int PurchaseId { get; set; }
    public int ShopId { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    public Shop? Shop { get; set; }
    public Supplier? Supplier { get; set; }
    public Warehouse? Warehouse { get; set; }
    public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
}
