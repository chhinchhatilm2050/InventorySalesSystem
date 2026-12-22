namespace InventorySalesSystem.Models.Entities;

public class User
{
    public int UserId { get; set; }
    public int? ShopId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public Shop? Shop { get; set; }
}
