using System.ComponentModel.DataAnnotations;
using CalcadosStore.Application.DTOs;
using CalcadosStore.Domain.Entities;

namespace CalcadosStore.Web.Areas.Admin.Models;

public class ProductFormViewModel
{
    public ProductEditDto Product { get; set; } = new();

    public List<ProductVariant> Variants { get; set; } = new();
    public List<ProductImage> Images { get; set; } = new();

    public IReadOnlyList<Category> Categories { get; set; } = new List<Category>();
    public IReadOnlyList<Brand> Brands { get; set; } = new List<Brand>();
}

public class VariantFormViewModel
{
    [Required]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Informe a numeração.")]
    public string Size { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a cor.")]
    public string Color { get; set; } = string.Empty;

    public string? Model { get; set; }

    [Required(ErrorMessage = "Informe o SKU.")]
    public string Sku { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Estoque não pode ser negativo.")]
    public int StockQuantity { get; set; }

    public decimal? PriceOverride { get; set; }
}

public class ImageFormViewModel
{
    [Required]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Informe a URL da imagem.")]
    [Display(Name = "URL da imagem")]
    public string Url { get; set; } = string.Empty;

    public bool IsMain { get; set; }
}
