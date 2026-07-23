using CalcadosStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;
    private readonly IContactService _contactService;

    public DashboardController(IProductService productService, IOrderService orderService, IContactService contactService)
    {
        _productService = productService;
        _orderService = orderService;
        _contactService = contactService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalProducts = (await _productService.GetAllForAdminAsync()).Count;
        var orders = await _orderService.GetAllForAdminAsync();
        ViewBag.TotalOrders = orders.Count;
        ViewBag.RevenueTotal = orders.Sum(o => o.Total);
        ViewBag.PendingMessages = (await _contactService.GetAllAsync()).Count(m => !m.Answered);

        return View(orders.Take(10).ToList());
    }
}
