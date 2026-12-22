using System.Security.Claims;
using InventorySalesSystem.Data;
using InventorySalesSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<InventorySalesSystem.Models.Entities.User> _passwordHasher = new();

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectAfterLogin(User.FindFirstValue(ClaimTypes.Role), returnUrl);

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        if (!string.Equals(user.Role, "DeveloperAdmin", StringComparison.OrdinalIgnoreCase) && !user.ShopId.HasValue)
        {
            ModelState.AddModelError(string.Empty, "This account is not assigned to a shop.");
            return View(model);
        }

        var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        await SignInUserAsync(user);

        return RedirectAfterLogin(user.Role, model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectAfterLogin(User.FindFirstValue(ClaimTypes.Role), null);

        return View(new RegisterShopViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterShopViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectAfterLogin(User.FindFirstValue(ClaimTypes.Role), null);

        if (!ModelState.IsValid)
            return View(model);

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        var shopName = model.ShopName.Trim();

        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
            return View(model);
        }

        if (await _db.Shops.AnyAsync(s => s.Name == shopName))
        {
            ModelState.AddModelError(nameof(model.ShopName), "A shop with this name already exists.");
            return View(model);
        }

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var shop = new InventorySalesSystem.Models.Entities.Shop
            {
                Name = shopName,
                Phone = string.IsNullOrWhiteSpace(model.ShopPhone) ? null : model.ShopPhone.Trim(),
                Address = string.IsNullOrWhiteSpace(model.ShopAddress) ? null : model.ShopAddress.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _db.Shops.Add(shop);
            await _db.SaveChangesAsync();

            var user = new InventorySalesSystem.Models.Entities.User
            {
                ShopId = shop.ShopId,
                FullName = model.OwnerFullName.Trim(),
                Email = normalizedEmail,
                Role = "ShopOwner",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["Success"] = "Shop registered successfully. Please login.";
            return RedirectToAction(nameof(Login));
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private async Task SignInUserAsync(InventorySalesSystem.Models.Entities.User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        if (user.ShopId.HasValue)
            claims.Add(new Claim("ShopId", user.ShopId.Value.ToString()));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true, AllowRefresh = true });
    }

    private IActionResult RedirectAfterLogin(string? role, string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        if (string.Equals(role, "DeveloperAdmin", StringComparison.OrdinalIgnoreCase))
            return Redirect("/Admin");

        return RedirectToAction("Index", "Home");
    }
}
