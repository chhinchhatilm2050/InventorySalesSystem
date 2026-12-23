using System.ComponentModel.DataAnnotations;
using InventorySalesSystem.Models.Validation;

namespace InventorySalesSystem.Models.Entities;

public class Category
{
    public int CategoryId { get; set; }
    public int ShopId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100)]
    [SafeText]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    [SafeText]
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Shop? Shop { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
