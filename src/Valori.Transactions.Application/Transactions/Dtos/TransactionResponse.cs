namespace Valori.Transactions.Application.Transactions.Dtos;

/// <summary>
/// Representação de saída de uma transação processada (POST 201 e itens do GET).
/// PaymentMethod e Brand são devolvidos na forma canônica ('credito'/'debito',
/// 'Visa'/'Mastercard'/'Elo'). OriginalValue e NetValue em CENTAVOS inteiros.
/// </summary>
public sealed record TransactionResponse(
    int Id,
    Guid PublicId,
    string Nsu,
    string MerchantId,
    DateTime PaymentDate,
    string PaymentMethod,
    string Brand,
    int OriginalValue,
    int NetValue,
    bool IsAnticipated,
    DateTime ProcessedAt
);
