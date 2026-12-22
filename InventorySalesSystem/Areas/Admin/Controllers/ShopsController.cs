using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "DeveloperAdmin")]
public class ShopsController : Controller
{
    private readonly IAdminShopService _shopService;
    private readonly IAdminUserService _userService;

    public ShopsController(IAdminShopService shopService, IAdminUserService userService)
    {
        _shopService = shopService;
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var shops = await _shopService.GetShopsAsync();
        return View(shops);
    }

    public IActionResult Create()
    {
        var model = new AdminShopCreateViewModel();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminShopCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var created = await _shopService.CreateShopAsync(model.Shop, model.Owner);
        if (!created)
        {
            ModelState.AddModelError(string.Empty, "A shop with this name already exists.");
            return View(model);
        }

        TempData["Success"] = "Shop created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var shop = await _shopService.GetShopAsync(id);
        if (shop is null) return NotFound();
        return View(shop);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ShopViewModel model)
    {
        if (id != model.ShopId) return NotFound();
        if (!ModelState.IsValid) return View(model);

        var updated = await _shopService.UpdateShopAsync(model);
        if (!updated)
        {
            ModelState.AddModelError(string.Empty, "Could not update shop. Name may already be in use.");
            return View(model);
        }

        TempData["Success"] = "Shop updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var changed = await _shopService.ToggleShopActiveAsync(id);
        TempData[changed ? "Success" : "Error"] = changed ? "Shop status updated." : "Shop not found.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Users(int id)
    {
        var shop = await _shopService.GetShopAsync(id);
        if (shop is null) return NotFound();

        ViewBag.Shop = shop;
        var users = await _userService.GetUsersByShopAsync(id);
        return View(users);
    }
}
