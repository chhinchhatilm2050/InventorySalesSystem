namespace InventorySalesSystem.Models.ViewModels;

public class AdminShopCreateViewModel
{
    public ShopViewModel Shop { get; set; } = new();
    public ShopOwnerCreateViewModel Owner { get; set; } = new();
}
