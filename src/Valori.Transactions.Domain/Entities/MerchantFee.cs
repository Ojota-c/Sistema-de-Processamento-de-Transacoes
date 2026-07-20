using Valori.Transactions.Domain.Enums;

namespace Valori.Transactions.Domain.Entities;

/// <summary>
/// Taxa aplicada a uma combinação (estabelecimento + método + bandeira).
/// Mapeia a tabela <c>MerchantFees</c>. A combinação
/// (<see cref="MerchantId"/>, <see cref="PaymentMethod"/>, <see cref="Brand"/>) é única.
/// </summary>
public sealed class MerchantFee
{
    /// <summary>Chave primária técnica (identity no banco).</summary>
    public int Id { get; set; }

    /// <summary>Identificador de negócio do estabelecimento dono da taxa.</summary>
    public string MerchantId { get; set; } = string.Empty;

    /// <summary>Método de pagamento ao qual a taxa se aplica.</summary>
    public PaymentMethod PaymentMethod { get; set; }

    /// <summary>Bandeira à qual a taxa se aplica.</summary>
    public Brand Brand { get; set; }

    /// <summary>Taxa da combinação (fração decimal, ex.: 0.0230 = 2,30%).</summary>
    public decimal Fee { get; set; }

    /// <summary>Data de criação do registro (definida no banco via DEFAULT GETDATE()).</summary>
    public DateTime CreatedAt { get; set; }
}
