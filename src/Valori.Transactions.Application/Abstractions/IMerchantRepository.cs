using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Application.Abstractions;

/// <summary>
/// Contrato de acesso a estabelecimentos (merchants).
/// Implementado na camada de Infrastructure (EF Core) — Etapa 5.
/// </summary>
public interface IMerchantRepository
{
    /// <summary>
    /// Busca um merchant pela sua chave de negócio (<paramref name="merchantId"/>).
    /// Retorna <c>null</c> quando não existe (alimenta o caso D3 -> 404).
    /// </summary>
    Task<Merchant?> GetByMerchantIdAsync(string merchantId, CancellationToken ct);
}
