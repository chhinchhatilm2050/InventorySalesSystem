using System.Security.Claims;
using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "DeveloperAdmin")]
public class HomeController : Controller
{
    private readonly IAdminShopService _shopService;
    private readonly IAdminUserService _userService;

    public HomeController(IAdminShopService shopService, IAdminUserService userService)
    {
        _shopService = shopService;
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var shops = await _shopService.GetShopsAsync();
        var users = await _userService.GetAllUsersAsync();

        ViewBag.TotalShops = shops.Count;
        ViewBag.ActiveShops = shops.Count(s => s.IsActive);
        ViewBag.InactiveShops = shops.Count(s => !s.IsActive);
        ViewBag.TotalUsers = users.Count;
        ViewBag.ActiveUsers = users.Count(u => u.IsActive);
        ViewBag.ShopOwners = users.Count(u => u.Role == "ShopOwner");
        ViewBag.Staff = users.Count(u => u.Role == "Staff");
        ViewBag.Shops = shops;
        return View();
    }
}
