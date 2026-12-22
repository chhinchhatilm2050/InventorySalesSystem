using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "DeveloperAdmin")]
public class UsersController : Controller
{
    private readonly IAdminShopService _shopService;
    private readonly IAdminUserService _userService;

    public UsersController(IAdminShopService shopService, IAdminUserService userService)
    {
        _shopService = shopService;
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllUsersAsync();
        return View(users);
    }

    public async Task<IActionResult> Create(int? shopId = null)
    {
        var model = new ShopUserViewModel();
        if (shopId.HasValue) model.ShopId = shopId.Value;
        await PopulateShopsAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ShopUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateShopsAsync();
            return View(model);
        }

        var result = await _shopService.CreateShopUserAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not create user.");
            await PopulateShopsAsync();
            return View(model);
        }

        TempData["Success"] = "User created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var result = await _shopService.ToggleUserActiveAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Success ? "User status updated." : (result.Error ?? "User not found.");
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateShopsAsync()
    {
        var shops = await _shopService.GetShopsAsync();
        ViewBag.Shops = shops.Where(s => s.IsActive).ToList();
    }
}
