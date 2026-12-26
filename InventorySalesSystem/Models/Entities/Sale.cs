namespace InventorySalesSystem.Models.Entities;

public class Sale
{
    public int SaleId { get; set; }
    public int ShopId { get; set; }
    public int? CustomerId { get; set; }
    public int? OrderId { get; set; }
    public int WarehouseId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;

    public Shop? Shop { get; set; }
    public Customer? Customer { get; set; }
    public Order? Order { get; set; }
    public Warehouse? Warehouse { get; set; }
    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
}
