using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Domain.Entities;
using Valori.Transactions.Infrastructure.Persistence;

namespace Valori.Transactions.Infrastructure.Repositories;

/// <summary>Implementação EF Core de <see cref="IProcessedTransactionRepository"/>.</summary>
public sealed class ProcessedTransactionRepository : IProcessedTransactionRepository
{
    // Códigos de erro do SQL Server para violação de índice/constraint UNIQUE.
    private const int SqlUniqueIndexViolation = 2601;
    private const int SqlUniqueConstraintViolation = 2627;

    private readonly AppDbContext _db;

    public ProcessedTransactionRepository(AppDbContext db) => _db = db;

    public async Task<ProcessedTransaction> AddAsync(ProcessedTransaction transaction, CancellationToken ct)
    {
        _db.ProcessedTransactions.Add(transaction);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            // Traduz a violação de unicidade do SQL Server para uma exceção da Application,
            // de modo que a camada de aplicação não dependa do EF Core / provider.
            throw new DuplicateTransactionException(
                "Já existe uma transação com o identificador (UUID) informado.", ex);
        }

        return transaction; // Id preenchido pelo banco (identity) após o SaveChanges.
    }

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is SqlException sql
        && (sql.Number == SqlUniqueIndexViolation || sql.Number == SqlUniqueConstraintViolation);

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
