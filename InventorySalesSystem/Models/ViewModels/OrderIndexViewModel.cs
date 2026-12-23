namespace InventorySalesSystem.Models.ViewModels;

public class OrderIndexViewModel
{
    public IReadOnlyList<InventorySalesSystem.Models.Entities.Order> Orders { get; set; } = new List<InventorySalesSystem.Models.Entities.Order>();
    public string? Status { get; set; }
}
