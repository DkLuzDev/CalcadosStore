using CalcadosStore.Application.DTOs;
using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using CalcadosStore.Domain.Interfaces;
using CalcadosStore.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Areas.Admin.Controllers;

public class ProductsController : AdminBaseController
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IBrandService _brandService;
    private readonly IUnitOfWork _uow; // used directly here for variant/image sub-resources

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IBrandService brandService,
        IUnitOfWork uow)
    {
        _productService = productService;
        _categoryService = categoryService;
        _brandService = brandService;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllForAdminAsync();
        return View(products);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormViewModel(null));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductEditDto dto)
    {
        if (!ModelState.IsValid)
        {
            var vm = await BuildFormViewModel(null);
            vm.Product = dto;
            return View(vm);
        }

        var id = await _productService.CreateAsync(dto);
        TempData["SuccessMessage"] = "Produto criado com sucesso. Agora adicione variações (tamanho/cor) e imagens.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vm = await BuildFormViewModel(id);
        if (vm.Product.Id == 0) return NotFound();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductEditDto dto)
    {
        if (!ModelState.IsValid)
        {
            var vm = await BuildFormViewModel(dto.Id);
            vm.Product = dto;
            return View(vm);
        }

        await _productService.UpdateAsync(dto);
        TempData["SuccessMessage"] = "Produto atualizado com sucesso.";
        return RedirectToAction(nameof(Edit), new { id = dto.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _productService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Produto removido (inativado) com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // --- Variants (tamanho/cor/modelo) ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddVariant(VariantFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _uow.ProductVariants.AddAsync(new ProductVariant
            {
                ProductId = model.ProductId,
                Size = model.Size,
                Color = model.Color,
                Model = model.Model,
                Sku = model.Sku,
                StockQuantity = model.StockQuantity,
                PriceOverride = model.PriceOverride
            });
            await _uow.SaveChangesAsync();
            TempData["SuccessMessage"] = "Variação adicionada.";
        }
        else
        {
            TempData["ErrorMessage"] = "Preencha todos os campos obrigatórios da variação.";
        }

        return RedirectToAction(nameof(Edit), new { id = model.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveVariant(int variantId, int productId)
    {
        var variant = await _uow.ProductVariants.GetByIdAsync(variantId);
        if (variant is not null)
        {
            _uow.ProductVariants.Remove(variant);
            await _uow.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    // --- Images ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddImage(ImageFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _uow.ProductImages.AddAsync(new ProductImage
            {
                ProductId = model.ProductId,
                Url = model.Url,
                IsMain = model.IsMain
            });
            await _uow.SaveChangesAsync();
            TempData["SuccessMessage"] = "Imagem adicionada.";
        }

        return RedirectToAction(nameof(Edit), new { id = model.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveImage(int imageId, int productId)
    {
        var image = await _uow.ProductImages.GetByIdAsync(imageId);
        if (image is not null)
        {
            _uow.ProductImages.Remove(image);
            await _uow.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    private async Task<ProductFormViewModel> BuildFormViewModel(int? id)
    {
        var vm = new ProductFormViewModel
        {
            Categories = await _categoryService.GetAllAsync(),
            Brands = await _brandService.GetAllAsync()
        };

        if (id.HasValue)
        {
            var product = await _productService.GetForEditAsync(id.Value);
            if (product is not null)
            {
                vm.Product = new ProductEditDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Slug = product.Slug,
                    Description = product.Description,
                    ShortDescription = product.ShortDescription,
                    Price = product.Price,
                    Sku = product.Sku,
                    BrandId = product.BrandId,
                    CategoryId = product.CategoryId,
                    IsActive = product.IsActive
                };
                vm.Variants = product.Variants.ToList();
                vm.Images = product.Images.ToList();
            }
        }

        return vm;
    }
}
