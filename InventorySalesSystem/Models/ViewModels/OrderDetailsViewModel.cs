namespace InventorySalesSystem.Models.ViewModels;

public class OrderDetailsViewModel
{
    public InventorySalesSystem.Models.Entities.Order Order { get; set; } = null!;
    public ConvertOrderToSaleViewModel? Convert { get; set; }
}
