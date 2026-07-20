namespace Valori.Transactions.Domain.Entities;

/// <summary>
/// Estabelecimento (merchant) que envia transações para processamento.
/// Mapeia a tabela <c>Merchants</c>.
/// </summary>
public sealed class Merchant
{
    /// <summary>Chave primária técnica (identity no banco).</summary>
    public int Id { get; set; }

    /// <summary>Identificador de negócio do estabelecimento (ex.: "M001"). Único.</summary>
    public string MerchantId { get; set; } = string.Empty;

    /// <summary>Nome do estabelecimento.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Taxa de antecipação (fração decimal, ex.: 0.0150 = 1,50%).
    /// Aplicada ao valor bruto somente quando a transação é antecipada.
    /// </summary>
    public decimal AnticipationFee { get; set; }

    /// <summary>Data de criação do registro (definida no banco via DEFAULT GETDATE()).</summary>
    public DateTime CreatedAt { get; set; }
}
