using InventorySalesSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class ProductIndexViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = new List<Product>();
    public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    public int? CategoryId { get; set; }
    public string? Search { get; set; }
}
