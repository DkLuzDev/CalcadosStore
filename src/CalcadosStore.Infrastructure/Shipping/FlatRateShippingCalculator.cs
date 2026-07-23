using CalcadosStore.Domain.Interfaces;

namespace CalcadosStore.Infrastructure.Shipping;

/// <summary>
/// Simple flat-rate/free-above-threshold shipping used during development.
///
/// TO INTEGRATE A REAL CARRIER (Correios, Melhor Envio, Jadlog...):
///   1. Create e.g. "MelhorEnvioShippingCalculator : IShippingCalculator" in this folder,
///      calling the carrier API with the destination ZIP and package weight/dimensions.
///   2. In Program.cs, replace the DI registration:
///        builder.Services.AddScoped<IShippingCalculator, MelhorEnvioShippingCalculator>();
///   CheckoutController and views only depend on IShippingCalculator, so nothing else changes.
/// </summary>
public class FlatRateShippingCalculator : IShippingCalculator
{
    public Task<IReadOnlyList<ShippingQuote>> CalculateAsync(string destinationZipCode, decimal cartWeightKg, decimal cartTotal)
    {
        var quotes = new List<ShippingQuote>
        {
            new() { Method = "PAC (Econômico)", Cost = cartTotal >= 300 ? 0m : 24.90m, EstimatedDays = 7 },
            new() { Method = "SEDEX (Expresso)", Cost = 39.90m, EstimatedDays = 2 }
        };

        return Task.FromResult<IReadOnlyList<ShippingQuote>>(quotes);
    }
}
