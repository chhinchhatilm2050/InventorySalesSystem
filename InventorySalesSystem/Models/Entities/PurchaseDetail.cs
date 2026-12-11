namespace InventorySalesSystem.Models.Entities;

public class PurchaseDetail
{
    public int PurchaseDetailId { get; set; }
    public int PurchaseId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }

    public Purchase? Purchase { get; set; }
    public Product? Product { get; set; }
}
