namespace CalcadosStore.Domain.Interfaces;

public class ShippingQuote
{
    public string Method { get; set; } = string.Empty; // ex: "PAC", "SEDEX", "Retirada"
    public decimal Cost { get; set; }
    public int EstimatedDays { get; set; }
}

/// <summary>
/// Same idea as IPaymentGateway: swap FlatRateShippingCalculator for a real integration
/// (Correios, Melhor Envio, Jadlog...) by implementing this interface, without touching
/// Checkout controllers or views.
/// </summary>
public interface IShippingCalculator
{
    Task<IReadOnlyList<ShippingQuote>> CalculateAsync(string destinationZipCode, decimal cartWeightKg, decimal cartTotal);
}
