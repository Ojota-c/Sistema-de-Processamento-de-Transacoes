using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Infrastructure.Persistence.Configurations;

/// <summary>Mapeamento de <see cref="Merchant"/> para a tabela existente <c>Merchants</c>.</summary>
public sealed class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> builder)
    {
        builder.ToTable("Merchants");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.MerchantId)
            .HasColumnType("varchar(50)")
            .IsRequired();
        // MerchantId é a chave de negócio (UNIQUE no banco) referenciada pelas FKs.
        builder.HasIndex(x => x.MerchantId).IsUnique();

        builder.Property(x => x.Name)
            .HasColumnType("varchar(200)")
            .IsRequired();

        builder.Property(x => x.AnticipationFee)
            .HasColumnType("decimal(5,4)")
            .IsRequired();

        // CreatedAt tem DEFAULT GETDATE() no banco -> gerado no INSERT (não enviado pela app).
        builder.Property(x => x.CreatedAt)
            .HasColumnType("datetime2")
            .ValueGeneratedOnAdd();
    }
}
