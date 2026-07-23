using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Areas.Admin.Controllers;

public class BrandsController : AdminBaseController
{
    private readonly IBrandService _brandService;
    public BrandsController(IBrandService brandService) => _brandService = brandService;

    public async Task<IActionResult> Index() => View(await _brandService.GetAllAsync());

    public IActionResult Create() => View(new Brand());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Brand brand)
    {
        if (!ModelState.IsValid) return View(brand);

        await _brandService.CreateAsync(brand);
        TempData["SuccessMessage"] = "Marca criada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);
        if (brand is null) return NotFound();
        return View(brand);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Brand brand)
    {
        if (!ModelState.IsValid) return View(brand);

        await _brandService.UpdateAsync(brand);
        TempData["SuccessMessage"] = "Marca atualizada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _brandService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Marca removida com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
