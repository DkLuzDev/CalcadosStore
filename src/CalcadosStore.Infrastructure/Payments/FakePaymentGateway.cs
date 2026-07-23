using CalcadosStore.Domain.Interfaces;

namespace CalcadosStore.Infrastructure.Payments;

/// <summary>
/// Development/demo implementation: approves every payment instantly so the checkout
/// flow can be built and tested end-to-end before a real gateway contract is signed.
///
/// TO INTEGRATE A REAL GATEWAY (Mercado Pago, PagSeguro, Stripe, Pix...):
///   1. Add the provider's NuGet SDK (or call its REST API with HttpClient) here in
///      Infrastructure/Payments/.
///   2. Create e.g. "MercadoPagoGateway : IPaymentGateway" implementing ProcessPaymentAsync.
///   3. In Program.cs, replace the DI registration:
///        builder.Services.AddScoped<IPaymentGateway, MercadoPagoGateway>();
///   No change is needed in OrderService, controllers or views - they only depend on
///   the IPaymentGateway interface.
/// </summary>
public class FakePaymentGateway : IPaymentGateway
{
    public string ProviderName => "Fake (Desenvolvimento)";

    public Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
    {
        var result = new PaymentResult
        {
            Success = true,
            TransactionId = $"FAKE-{Guid.NewGuid():N}"[..20]
        };
        return Task.FromResult(result);
    }
}
