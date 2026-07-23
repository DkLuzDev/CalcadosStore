using CalcadosStore.Application.DTOs;
using CalcadosStore.Application.Interfaces;
using CalcadosStore.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;
    private readonly IContactService _contactService;

    public HomeController(IProductService productService, IContactService contactService)
    {
        _productService = productService;
        _contactService = contactService;
    }

    public async Task<IActionResult> Index()
    {
        var featured = await _productService.SearchAsync(new ProductFilter { PageSize = 8, SortBy = "newest" });
        return View(featured.Items);
    }

    public IActionResult About() => View();

    public IActionResult PrivacyPolicy() => View();

    public IActionResult Terms() => View();

    [HttpGet]
    public IActionResult Contact() => View(new ContactViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        await _contactService.SubmitAsync(new Domain.Entities.ContactMessage
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            Subject = model.Subject,
            Message = model.Message
        });

        TempData["SuccessMessage"] = "Mensagem enviada! Entraremos em contato em breve.";
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Error() => View();
}
