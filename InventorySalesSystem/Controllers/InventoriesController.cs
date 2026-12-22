using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ShopOwner,Staff")]
public class InventoriesController : Controller
{
    private readonly IInventoryService _service;

    public InventoriesController(IInventoryService service) => _service = service;

    public async Task<IActionResult> Index(int? warehouseId, int? productId, bool lowStockOnly = false)
    {
        var items = await _service.GetAllAsync(warehouseId, productId, lowStockOnly);
        var warehouses = await _service.GetWarehousesAsync();
        var products = await _service.GetProductsAsync();

        var vm = new InventoryIndexViewModel
        {
            Items = items,
            WarehouseId = warehouseId,
            ProductId = productId,
            LowStockOnly = lowStockOnly,
            Warehouses = warehouses.Select(w => new SelectListItem { Value = w.WarehouseId.ToString(), Text = w.Name }),
            Products = products.Select(p => new SelectListItem { Value = p.ProductId.ToString(), Text = $"{p.Sku} - {p.Name}" })
        };

        return View(vm);
    }

    public async Task<IActionResult> Adjust(int? productId, int? warehouseId)
    {
        var vm = new StockAdjustViewModel
        {
            ProductId = productId,
            WarehouseId = warehouseId
        };
        await PopulateAdjustDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adjust(StockAdjustViewModel vm)
    {
        if (vm.QuantityDelta == 0)
        {
            ModelState.AddModelError(nameof(StockAdjustViewModel.QuantityDelta), "Quantity change cannot be zero.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateAdjustDropdownsAsync(vm);
            return View(vm);
        }

        var result = await _service.AdjustStockAsync(vm.ProductId!.Value, vm.WarehouseId!.Value, vm.QuantityDelta!.Value, vm.Notes);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not adjust stock.");
            await PopulateAdjustDropdownsAsync(vm);
            return View(vm);
        }

        TempData["Success"] = "Stock adjusted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateAdjustDropdownsAsync(StockAdjustViewModel vm)
    {
        var products = await _service.GetProductsAsync();
        var warehouses = await _service.GetWarehousesAsync();

        vm.Products = products.Select(p => new SelectListItem
        {
            Value = p.ProductId.ToString(),
            Text = $"{p.Sku} - {p.Name}"
        });

        vm.Warehouses = warehouses.Select(w => new SelectListItem
        {
            Value = w.WarehouseId.ToString(),
            Text = $"{w.Code} - {w.Name}"
        });
    }
}

