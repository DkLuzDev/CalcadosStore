using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Areas.Admin.Controllers;

public class OrdersController : AdminBaseController
{
    private readonly IOrderService _orderService;
    public OrdersController(IOrderService orderService) => _orderService = orderService;

    public async Task<IActionResult> Index() => View(await _orderService.GetAllForAdminAsync());

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        await _orderService.UpdateStatusAsync(id, status);
        TempData["SuccessMessage"] = "Status do pedido atualizado.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
