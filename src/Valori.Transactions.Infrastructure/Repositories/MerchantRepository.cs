using Microsoft.EntityFrameworkCore;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Domain.Entities;
using Valori.Transactions.Infrastructure.Persistence;

namespace Valori.Transactions.Infrastructure.Repositories;

/// <summary>Implementação EF Core de <see cref="IMerchantRepository"/>.</summary>
public sealed class MerchantRepository : IMerchantRepository
{
    private readonly AppDbContext _db;

    public MerchantRepository(AppDbContext db) => _db = db;

    public Task<Merchant?> GetByMerchantIdAsync(string merchantId, CancellationToken ct) =>
        _db.Merchants
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.MerchantId == merchantId, ct);
}
