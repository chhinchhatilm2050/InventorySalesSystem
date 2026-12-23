using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Controllers;

[Authorize(Roles = "ShopOwner,Staff")]
public class OrdersController : Controller
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service) => _service = service;

    public async Task<IActionResult> Index(string? status)
    {
        var orders = await _service.GetAllAsync(status);
        var vm = new OrderIndexViewModel
        {
            Orders = orders,
            Status = status
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _service.GetByIdAsync(id);
        if (order is null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new OrderCreateViewModel();
        await PopulateDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderCreateViewModel vm)
    {
        var cleanedItems = (vm.Items ?? new List<OrderLineItemViewModel>())
            .Where(i => i.ProductId.HasValue && i.Quantity > 0)
            .ToList();

        if (cleanedItems.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Add at least one valid product line (product and quantity).");
        }

        var duplicateProduct = cleanedItems
            .Where(i => i.ProductId.HasValue)
            .GroupBy(i => i.ProductId!.Value)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicateProduct != null)
        {
            ModelState.AddModelError(string.Empty, "Each product can appear only once in the order. Combine quantities into a single line.");
        }

        if (!ModelState.IsValid)
        {
            vm.Items = cleanedItems.Count > 0 ? cleanedItems : new List<OrderLineItemViewModel> { new() };
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        var order = new Order
        {
            CustomerId = vm.CustomerId!.Value,
            OrderDate = vm.OrderDate,
            Status = "Pending"
        };

        var details = cleanedItems.Select(i => new OrderDetail
        {
            ProductId = i.ProductId!.Value,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.Quantity * i.UnitPrice
        }).ToList();

        var result = await _service.CreateAsync(order, details);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not create order.");
            vm.Items = cleanedItems;
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        TempData["Success"] = $"Order #{result.Order!.OrderId} created.";
        return RedirectToAction(nameof(Details), new { id = result.Order.OrderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _service.CancelAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Could not cancel order.";
        }
        else
        {
            TempData["Success"] = "Order cancelled.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateDropdownsAsync(OrderCreateViewModel vm)
    {
        var customers = await _service.GetCustomersAsync();
        var products = await _service.GetProductsAsync();

        vm.Customers = customers.Select(c => new SelectListItem { Value = c.CustomerId.ToString(), Text = c.FullName });
        vm.Products = products.Select(p => new SelectListItem { Value = p.ProductId.ToString(), Text = $"{p.Sku} - {p.Name}" });
    }
}
