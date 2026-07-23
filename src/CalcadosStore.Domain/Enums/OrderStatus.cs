namespace CalcadosStore.Domain.Enums;

public enum OrderStatus
{
    AguardandoPagamento = 0,
    PagamentoAprovado = 1,
    EmSeparacao = 2,
    Enviado = 3,
    Entregue = 4,
    Cancelado = 5
}

public enum PaymentStatus
{
    Pendente = 0,
    Aprovado = 1,
    Recusado = 2,
    Estornado = 3
}
