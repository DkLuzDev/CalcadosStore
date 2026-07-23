using CalcadosStore.Application.DTOs;
using CalcadosStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IBrandService _brandService;

    public ProductsController(IProductService productService, ICategoryService categoryService, IBrandService brandService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _brandService = brandService;
    }

    // GET /Products?SearchTerm=...&CategoryId=...&BrandId=...&Size=...&MinPrice=...&MaxPrice=...&SortBy=...
    public async Task<IActionResult> Index([FromQuery] ProductFilter filter)
    {
        var result = await _productService.SearchAsync(filter);

        ViewBag.Categories = await _categoryService.GetAllAsync();
        ViewBag.Brands = await _brandService.GetAllAsync();
        ViewBag.Filter = filter;

        return View(result);
    }

    // GET /produto/{slug}
    public async Task<IActionResult> Details(string slug)
    {
        var product = await _productService.GetDetailBySlugAsync(slug);
        if (product is null) return NotFound();

        return View(product);
    }
}
