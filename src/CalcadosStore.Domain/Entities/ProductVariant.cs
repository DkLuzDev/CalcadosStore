namespace CalcadosStore.Domain.Entities;

/// <summary>
/// Represents a purchasable combination of size/color/model for a product.
/// Stock and price are controlled per-variant, which is how real shoe catalogs work
/// (e.g. "Tênis X, tamanho 42, cor preta" may have different stock than tamanho 40).
/// </summary>
public class ProductVariant : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string Size { get; set; } = string.Empty;   // numeração, ex: "40"
    public string Color { get; set; } = string.Empty;  // ex: "Preto"
    public string? Model { get; set; }                 // ex: "Cano alto"

    public string Sku { get; set; } = string.Empty;
    public int StockQuantity { get; set; }

    /// <summary>Null = use the parent Product.Price.</summary>
    public decimal? PriceOverride { get; set; }

    public decimal EffectivePrice => PriceOverride ?? Product?.Price ?? 0m;

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
