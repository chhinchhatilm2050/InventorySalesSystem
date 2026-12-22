using System.ComponentModel.DataAnnotations;

namespace InventorySalesSystem.Models.Entities;

public class Category
{
    public int CategoryId { get; set; }
    public int ShopId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Shop? Shop { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
