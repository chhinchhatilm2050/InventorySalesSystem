namespace InventorySalesSystem.Models.ViewModels;

public class AdminUserListItemViewModel
{
    public int UserId { get; set; }
    public int? ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
