using Microsoft.EntityFrameworkCore;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Domain.Enums;
using Valori.Transactions.Infrastructure.Persistence;

namespace Valori.Transactions.Infrastructure.Repositories;

/// <summary>Implementação EF Core de <see cref="IMerchantFeeRepository"/>.</summary>
public sealed class MerchantFeeRepository : IMerchantFeeRepository
{
    private readonly AppDbContext _db;

    public MerchantFeeRepository(AppDbContext db) => _db = db;

    public async Task<decimal?> GetFeeAsync(string merchantId, PaymentMethod method, Brand brand, CancellationToken ct)
    {
        // Projeta a Fee para decimal? de modo que a AUSÊNCIA de linha resulte em null (caso D2),
        // distinguindo-a de uma taxa cadastrada igual a zero. A comparação dos enums é traduzida
        // pelo value converter para o texto canônico (ex.: WHERE PaymentMethod = 'credito').
        return await _db.MerchantFees
            .AsNoTracking()
            .Where(f => f.MerchantId == merchantId && f.PaymentMethod == method && f.Brand == brand)
            .Select(f => (decimal?)f.Fee)
            .FirstOrDefaultAsync(ct);
    }
}
