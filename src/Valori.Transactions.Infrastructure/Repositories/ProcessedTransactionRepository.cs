using Microsoft.EntityFrameworkCore;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Domain.Entities;
using Valori.Transactions.Infrastructure.Persistence;

namespace Valori.Transactions.Infrastructure.Repositories;

/// <summary>Implementação EF Core de <see cref="IProcessedTransactionRepository"/>.</summary>
public sealed class ProcessedTransactionRepository : IProcessedTransactionRepository
{
    private readonly AppDbContext _db;

    public ProcessedTransactionRepository(AppDbContext db) => _db = db;

    public async Task<ProcessedTransaction> AddAsync(ProcessedTransaction transaction, CancellationToken ct)
    {
        _db.ProcessedTransactions.Add(transaction);
        await _db.SaveChangesAsync(ct);
        return transaction; // Id preenchido pelo banco (identity) após o SaveChanges.
    }

    public async Task<IReadOnlyList<ProcessedTransaction>> ListAsync(string? merchantId, string? nsu, CancellationToken ct)
    {
        IQueryable<ProcessedTransaction> query = _db.ProcessedTransactions.AsNoTracking();

        // Filtros opcionais e combináveis (AND): aplicados só quando informados (D11).
        if (!string.IsNullOrWhiteSpace(merchantId))
        {
            query = query.Where(t => t.MerchantId == merchantId);
        }

        if (!string.IsNullOrWhiteSpace(nsu))
        {
            query = query.Where(t => t.Nsu == nsu);
        }

        return await query
            .OrderBy(t => t.Id)
            .ToListAsync(ct);
    }
}
