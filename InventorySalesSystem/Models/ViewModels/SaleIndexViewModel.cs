namespace InventorySalesSystem.Models.ViewModels;

public class SaleIndexViewModel
{
    public IReadOnlyList<InventorySalesSystem.Models.Entities.Sale> Sales { get; set; } = new List<InventorySalesSystem.Models.Entities.Sale>();
    public string? Status { get; set; }
}
