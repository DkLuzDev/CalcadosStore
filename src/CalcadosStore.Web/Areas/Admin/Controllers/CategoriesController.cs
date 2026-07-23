using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Areas.Admin.Controllers;

public class CategoriesController : AdminBaseController
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService) => _categoryService = categoryService;

    public async Task<IActionResult> Index() => View(await _categoryService.GetAllAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _categoryService.GetAllAsync();
        return View(new Category());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View(category);
        }

        await _categoryService.CreateAsync(category);
        TempData["SuccessMessage"] = "Categoria criada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category is null) return NotFound();

        ViewBag.Categories = (await _categoryService.GetAllAsync()).Where(c => c.Id != id).ToList();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category category)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = (await _categoryService.GetAllAsync()).Where(c => c.Id != category.Id).ToList();
            return View(category);
        }

        await _categoryService.UpdateAsync(category);
        TempData["SuccessMessage"] = "Categoria atualizada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Categoria removida com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
