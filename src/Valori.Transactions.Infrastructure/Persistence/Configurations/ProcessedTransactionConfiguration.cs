using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Infrastructure.Persistence.Configurations;

/// <summary>Mapeamento de <see cref="ProcessedTransaction"/> para a tabela existente <c>ProcessedTransactions</c>.</summary>
public sealed class ProcessedTransactionConfiguration : IEntityTypeConfiguration<ProcessedTransaction>
{
    public void Configure(EntityTypeBuilder<ProcessedTransaction> builder)
    {
        builder.ToTable("ProcessedTransactions");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        // PublicId: identificador público único (UUID) gerado pela aplicação.
        builder.Property(x => x.PublicId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();
        builder.HasIndex(x => x.PublicId).IsUnique(); // espelha a UNIQUE do banco

        builder.Property(x => x.Nsu)
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.Property(x => x.MerchantId)
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.Property(x => x.PaymentDate)
            .HasColumnType("datetime2")
            .IsRequired();

        // Mesma conversão canônica de PaymentMethod/Brand (fonte única = PaymentEnums).
        builder.Property(x => x.PaymentMethod)
            .HasConversion(
                m => m.ToCanonicalString(),
                s => PaymentEnums.ParsePaymentMethod(s))
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.Brand)
            .HasConversion(
                b => b.ToCanonicalString(),
                s => PaymentEnums.ParseBrand(s))
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.OriginalValue)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.NetValue)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.IsAnticipated)
            .HasColumnType("bit")
            .IsRequired();

        // ProcessedAt é gravado pela aplicação (DateTime.UtcNow, D8) -> NÃO ValueGeneratedOnAdd.
        builder.Property(x => x.ProcessedAt)
            .HasColumnType("datetime2")
            .IsRequired();
    }
}
