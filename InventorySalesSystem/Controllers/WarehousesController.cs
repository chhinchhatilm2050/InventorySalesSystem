using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ShopOwner,Staff")]
public class WarehousesController : Controller
{
    private readonly IWarehouseService _service;

    public WarehousesController(IWarehouseService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        var warehouses = await _service.GetAllAsync();
        return View(warehouses);
    }

    public IActionResult Create() => View(new Warehouse());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Code,Name,Location")] Warehouse warehouse)
    {
        if (!string.IsNullOrWhiteSpace(warehouse.Code) && await _service.CodeExistsAsync(warehouse.Code))
        {
            ModelState.AddModelError(nameof(Warehouse.Code), "A warehouse with this code already exists.");
        }

        if (!ModelState.IsValid)
        {
            if (Request.Form.ContainsKey("fromModal"))
            {
                ViewBag.CreateModel = warehouse;
                ViewBag.ShowCreateModal = true;
                return View("Index", await _service.GetAllAsync());
            }
            return View(warehouse);
        }

        await _service.CreateAsync(warehouse);
        TempData["Success"] = "Warehouse created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var warehouse = await _service.GetByIdAsync(id);
        if (warehouse is null) return NotFound();
        return View(warehouse);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("WarehouseId,Code,Name,Location")] Warehouse warehouse)
    {
        if (id != warehouse.WarehouseId) return NotFound();

        var entity = await _service.GetByIdAsync(id);
        if (entity is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(warehouse.Code) && await _service.CodeExistsAsync(warehouse.Code, id))
        {
            ModelState.AddModelError(nameof(Warehouse.Code), "A warehouse with this code already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(warehouse);
        }

        entity.Code = warehouse.Code;
        entity.Name = warehouse.Name;
        entity.Location = warehouse.Location;
        await _service.UpdateAsync(entity);

        TempData["Success"] = "Warehouse updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var updated = await _service.ToggleActiveAsync(id);
        TempData[updated ? "Success" : "Error"] = updated
            ? "Warehouse status updated."
            : "Warehouse not found.";
        return RedirectToAction(nameof(Index));
    }
}

