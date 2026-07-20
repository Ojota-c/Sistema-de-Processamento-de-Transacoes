using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Application.Abstractions;

/// <summary>
/// Contrato de persistência/consulta das transações processadas.
/// Implementado na camada de Infrastructure (EF Core) — Etapa 5.
/// </summary>
public interface IProcessedTransactionRepository
{
    /// <summary>Persiste a transação processada e retorna a entidade com o Id gerado.</summary>
    Task<ProcessedTransaction> AddAsync(ProcessedTransaction transaction, CancellationToken ct);

    /// <summary>
    /// Lista as transações processadas. Os filtros <paramref name="merchantId"/> e
    /// <paramref name="nsu"/> são opcionais e combináveis (AND). Sem filtros, retorna todas;
    /// sem resultados, retorna lista vazia (D11).
    /// </summary>
    Task<IReadOnlyList<ProcessedTransaction>> ListAsync(string? merchantId, string? nsu, CancellationToken ct);
}
