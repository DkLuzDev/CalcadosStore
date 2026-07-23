namespace CalcadosStore.Domain.Interfaces;

public class PaymentRequest
{
    public string OrderNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // "Pix", "CartaoCredito", "Boleto"
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
}

public class PaymentResult
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? RedirectUrl { get; set; } // for gateways that need checkout redirect
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Every payment provider (Mercado Pago, PagSeguro, Stripe, Pix manual, etc.) implements
/// this single contract. To plug in a real gateway later, add one class in the
/// Infrastructure layer implementing this interface and register it in Program.cs -
/// no other layer needs to change. See CalcadosStore.Infrastructure.Payments.FakePaymentGateway
/// for a working stub used during development.
/// </summary>
public interface IPaymentGateway
{
    string ProviderName { get; }
    Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
}
