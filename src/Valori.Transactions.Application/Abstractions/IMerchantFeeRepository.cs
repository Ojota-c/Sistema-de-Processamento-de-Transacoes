using Valori.Transactions.Domain.Enums;

namespace Valori.Transactions.Application.Abstractions;

/// <summary>
/// Contrato de acesso às taxas por combinação (merchant + método + bandeira).
/// Implementado na camada de Infrastructure (EF Core) — Etapa 5.
/// </summary>
public interface IMerchantFeeRepository
{
    /// <summary>
    /// Retorna a taxa (fração decimal) cadastrada para a combinação, ou <c>null</c>
    /// quando NÃO há taxa cadastrada. O <c>null</c> alimenta diretamente o caso D2
    /// do <c>NetValueCalculator</c> (NetValue = 0).
    /// </summary>
    Task<decimal?> GetFeeAsync(string merchantId, PaymentMethod method, Brand brand, CancellationToken ct);
}
