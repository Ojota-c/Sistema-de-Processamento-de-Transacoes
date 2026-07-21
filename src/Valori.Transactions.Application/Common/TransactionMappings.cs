using Valori.Transactions.Application.Transactions.Dtos;
using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Application.Common;

/// <summary>
/// Mapeamento manual entidade -> DTO (sem AutoMapper).
/// Converte os enums para a forma canônica esperada na resposta (D6).
/// </summary>
public static class TransactionMappings
{
    public static TransactionResponse ToResponse(this ProcessedTransaction t) =>
        new(
            Id: t.Id,
            PublicId: t.PublicId,
            Nsu: t.Nsu,
            MerchantId: t.MerchantId,
            PaymentDate: t.PaymentDate,
            PaymentMethod: t.PaymentMethod.ToCanonicalString(),
            Brand: t.Brand.ToCanonicalString(),
            OriginalValue: t.OriginalValue,
            NetValue: t.NetValue,
            IsAnticipated: t.IsAnticipated,
            ProcessedAt: t.ProcessedAt
        );
}
