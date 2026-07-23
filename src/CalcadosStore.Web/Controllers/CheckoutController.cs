using CalcadosStore.Application.DTOs;
using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Interfaces;
using CalcadosStore.Infrastructure.Identity;
using CalcadosStore.Web.Infrastructure;
using CalcadosStore.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly IShippingCalculator _shippingCalculator;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutController(
        ICartService cartService,
        IOrderService orderService,
        IShippingCalculator shippingCalculator,
        UserManager<ApplicationUser> userManager)
    {
        _cartService = cartService;
        _orderService = orderService;
        _shippingCalculator = shippingCalculator;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var (customerId, anonymousId) = GetIdentity();
        var cart = await _cartService.GetCartAsync(customerId, anonymousId);

        if (!cart.Items.Any())
        {
            TempData["ErrorMessage"] = "Seu carrinho está vazio.";
            return RedirectToAction("Index", "Cart");
        }

        return View(new CheckoutViewModel { Cart = cart });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CalculateShipping(CheckoutViewModel model)
    {
        var (customerId, anonymousId) = GetIdentity();
        model.Cart = await _cartService.GetCartAsync(customerId, anonymousId);

        var quotes = await _shippingCalculator.CalculateAsync(model.ZipCode, cartWeightKg: 1.0m, cartTotal: model.Cart.Total);
        model.ShippingOptions = quotes.ToList();

        return View(nameof(Index), model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        var (customerId, anonymousId) = GetIdentity();
        model.Cart = await _cartService.GetCartAsync(customerId, anonymousId);

        if (!ModelState.IsValid || string.IsNullOrEmpty(model.SelectedShippingMethod))
        {
            var quotes = await _shippingCalculator.CalculateAsync(model.ZipCode, 1.0m, model.Cart.Total);
            model.ShippingOptions = quotes.ToList();
            TempData["ErrorMessage"] = "Confira os dados de entrega e pagamento antes de continuar.";
            return View(nameof(Index), model);
        }

        var quoteOptions = await _shippingCalculator.CalculateAsync(model.ZipCode, 1.0m, model.Cart.Total);
        var chosenQuote = quoteOptions.FirstOrDefault(q => q.Method == model.SelectedShippingMethod);

        var request = new CheckoutRequest
        {
            Address = new AddressDto
            {
                ZipCode = model.ZipCode,
                Street = model.Street,
                Number = model.Number,
                Complement = model.Complement,
                District = model.District,
                City = model.City,
                State = model.State
            },
            ShippingMethod = model.SelectedShippingMethod!,
            ShippingCost = chosenQuote?.Cost ?? 0,
            PaymentMethod = model.PaymentMethod
        };

        try
        {
            var confirmation = await _orderService.PlaceOrderAsync(customerId!, anonymousId, request);
            return RedirectToAction(nameof(Confirmation), new { orderId = confirmation.OrderId });
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            model.ShippingOptions = quoteOptions.ToList();
            return View(nameof(Index), model);
        }
    }

    public async Task<IActionResult> Confirmation(int orderId)
    {
        var (customerId, _) = GetIdentity();
        var order = await _orderService.GetByIdAsync(orderId, customerId);
        if (order is null) return NotFound();

        return View(order);
    }

    private (string? customerId, string anonymousId) GetIdentity()
    {
        var anonymousId = AnonymousCartHelper.GetOrCreateAnonymousId(HttpContext);
        var customerId = _userManager.GetUserId(User);
        return (customerId, anonymousId);
    }
}
