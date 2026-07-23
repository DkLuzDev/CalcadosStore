using CalcadosStore.Application.Interfaces;
using CalcadosStore.Web.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CalcadosStore.Infrastructure.Identity;

namespace CalcadosStore.Web.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(ICartService cartService, UserManager<ApplicationUser> userManager)
    {
        _cartService = cartService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var (customerId, anonymousId) = GetIdentity();
        var cart = await _cartService.GetCartAsync(customerId, anonymousId);
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productVariantId, int quantity = 1)
    {
        var (customerId, anonymousId) = GetIdentity();

        try
        {
            await _cartService.AddItemAsync(customerId, anonymousId, productVariantId, quantity);
            TempData["SuccessMessage"] = "Produto adicionado ao carrinho.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        var (customerId, anonymousId) = GetIdentity();
        await _cartService.UpdateQuantityAsync(customerId, anonymousId, cartItemId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var (customerId, anonymousId) = GetIdentity();
        await _cartService.RemoveItemAsync(customerId, anonymousId, cartItemId);
        return RedirectToAction(nameof(Index));
    }

    private (string? customerId, string anonymousId) GetIdentity()
    {
        var anonymousId = AnonymousCartHelper.GetOrCreateAnonymousId(HttpContext);
        var customerId = User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;
        return (customerId, anonymousId);
    }
}
