namespace CalcadosStore.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;

    /// <summary>Base/reference price. Individual variants may override it.</summary>
    public decimal Price { get; set; }

    public string Sku { get; set; } = string.Empty;

    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    /// <summary>Sum of all variant stock. Kept as a computed helper, not persisted.</summary>
    public int TotalStock => Variants?.Sum(v => v.StockQuantity) ?? 0;
}
