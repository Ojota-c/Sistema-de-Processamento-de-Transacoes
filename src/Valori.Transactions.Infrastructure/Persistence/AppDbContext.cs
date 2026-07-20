using Microsoft.EntityFrameworkCore;
using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Infrastructure.Persistence;

/// <summary>
/// DbContext da aplicação. Mapeia as tabelas EXISTENTES (criadas pelos scripts SQL);
/// nenhuma migration é gerada/aplicada. As configurations por entidade (Fluent API)
/// vivem em Persistence/Configurations.
/// </summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<MerchantFee> MerchantFees => Set<MerchantFee>();
    public DbSet<ProcessedTransaction> ProcessedTransactions => Set<ProcessedTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas as IEntityTypeConfiguration deste assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
