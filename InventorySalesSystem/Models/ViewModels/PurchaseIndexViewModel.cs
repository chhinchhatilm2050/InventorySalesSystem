namespace InventorySalesSystem.Models.ViewModels;

public class PurchaseIndexViewModel
{
    public IReadOnlyList<InventorySalesSystem.Models.Entities.Purchase> Purchases { get; set; } = new List<InventorySalesSystem.Models.Entities.Purchase>();
    public string? Status { get; set; }
}
