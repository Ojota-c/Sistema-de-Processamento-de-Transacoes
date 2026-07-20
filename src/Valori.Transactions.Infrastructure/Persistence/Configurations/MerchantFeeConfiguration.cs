using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Infrastructure.Persistence.Configurations;

/// <summary>Mapeamento de <see cref="MerchantFee"/> para a tabela existente <c>MerchantFees</c>.</summary>
public sealed class MerchantFeeConfiguration : IEntityTypeConfiguration<MerchantFee>
{
    public void Configure(EntityTypeBuilder<MerchantFee> builder)
    {
        builder.ToTable("MerchantFees");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.MerchantId)
            .HasColumnType("varchar(50)")
            .IsRequired();

        // PaymentMethod/Brand são texto no banco: conversão enum <-> forma canônica.
        // Fonte única = PaymentEnums (Application), garantindo casar com o seed
        // ('credito'/'debito' e 'Visa'/'Mastercard'/'Elo').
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

        builder.Property(x => x.Fee)
            .HasColumnType("decimal(5,4)")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnType("datetime2")
            .ValueGeneratedOnAdd();

        // Espelha a UNIQUE(MerchantId, PaymentMethod, Brand) do banco.
        builder.HasIndex(x => new { x.MerchantId, x.PaymentMethod, x.Brand }).IsUnique();
    }
}
