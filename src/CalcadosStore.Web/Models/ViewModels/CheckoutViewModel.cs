using System.ComponentModel.DataAnnotations;
using CalcadosStore.Application.DTOs;
using CalcadosStore.Domain.Interfaces;

namespace CalcadosStore.Web.Models.ViewModels;

public class CheckoutViewModel
{
    public CartDto Cart { get; set; } = new();

    [Required(ErrorMessage = "Informe o CEP.")]
    [Display(Name = "CEP")]
    public string ZipCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a rua.")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o número.")]
    public string Number { get; set; } = string.Empty;

    public string? Complement { get; set; }

    [Required(ErrorMessage = "Informe o bairro.")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a cidade.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o estado.")]
    [Display(Name = "UF")]
    public string State { get; set; } = string.Empty;

    public List<ShippingQuote> ShippingOptions { get; set; } = new();

    [Required(ErrorMessage = "Escolha uma forma de envio.")]
    [Display(Name = "Frete")]
    public string? SelectedShippingMethod { get; set; }

    [Required(ErrorMessage = "Escolha uma forma de pagamento.")]
    [Display(Name = "Pagamento")]
    public string PaymentMethod { get; set; } = "Pix";
}
