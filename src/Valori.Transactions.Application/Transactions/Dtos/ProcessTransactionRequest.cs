namespace Valori.Transactions.Application.Transactions.Dtos;

/// <summary>
/// Payload de entrada do endpoint POST /transactions/process.
/// PaymentMethod e Brand chegam como texto (validados/normalizados na camada Application).
/// Value é o valor bruto em CENTAVOS inteiros.
/// </summary>
public sealed record ProcessTransactionRequest(
    string Nsu,
    string MerchantId,
    DateTime PaymentDate,
    string PaymentMethod,
    string Brand,
    int Value,
    bool IsAnticipated
);
