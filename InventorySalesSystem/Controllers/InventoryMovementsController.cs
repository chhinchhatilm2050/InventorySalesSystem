using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ShopOwner,Staff")]
public class InventoryMovementsController : Controller
{
    private readonly IInventoryMovementService _service;

    public InventoryMovementsController(IInventoryMovementService service) => _service = service;

    public async Task<IActionResult> Index(int? productId, int? warehouseId, string? movementType, DateTime? fromDate, DateTime? toDate)
    {
        var movements = await _service.GetAllAsync(productId, warehouseId, movementType, fromDate, toDate);
        var products = await _service.GetProductsAsync();
        var warehouses = await _service.GetWarehousesAsync();
        var types = await _service.GetMovementTypesAsync();

        var vm = new InventoryMovementIndexViewModel
        {
            Movements = movements,
            ProductId = productId,
            WarehouseId = warehouseId,
            MovementType = movementType,
            FromDate = fromDate,
            ToDate = toDate,
            Products = products.Select(p => new SelectListItem { Value = p.ProductId.ToString(), Text = $"{p.Sku} - {p.Name}" }),
            Warehouses = warehouses.Select(w => new SelectListItem { Value = w.WarehouseId.ToString(), Text = w.Name }),
            MovementTypes = types.Select(t => new SelectListItem { Value = t, Text = t })
        };

        return View(vm);
    }
}

