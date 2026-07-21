using Valori.Transactions.Domain.Enums;

namespace Valori.Transactions.Domain.Entities;

/// <summary>
/// Resultado persistido do processamento de uma transação.
/// Mapeia a tabela <c>ProcessedTransactions</c>.
/// Valores monetários (<see cref="OriginalValue"/> e <see cref="NetValue"/>) em CENTAVOS inteiros.
/// </summary>
public sealed class ProcessedTransaction
{
    /// <summary>Chave primária técnica (identity no banco).</summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador público único da transação (UUID), gerado pelo servidor.
    /// É único no banco; o NSU, por sua vez, pode se repetir.
    /// </summary>
    public Guid PublicId { get; set; }

    /// <summary>NSU — identificador da transação no adquirente (pode se repetir).</summary>
    public string Nsu { get; set; } = string.Empty;

    /// <summary>Estabelecimento dono da transação.</summary>
    public string MerchantId { get; set; } = string.Empty;

    /// <summary>Data/hora do pagamento informada na requisição.</summary>
    public DateTime PaymentDate { get; set; }

    /// <summary>Método de pagamento da transação.</summary>
    public PaymentMethod PaymentMethod { get; set; }

    /// <summary>Bandeira da transação.</summary>
    public Brand Brand { get; set; }

    /// <summary>Valor bruto original, em centavos.</summary>
    public int OriginalValue { get; set; }

    /// <summary>Valor líquido calculado (a repassar), em centavos.</summary>
    public int NetValue { get; set; }

    /// <summary>Indica se a transação foi antecipada.</summary>
    public bool IsAnticipated { get; set; }

    /// <summary>
    /// Momento do processamento em UTC. Definido pela aplicação (DateTime.UtcNow — decisão D8);
    /// o DEFAULT GETDATE() do banco serve apenas como fallback.
    /// </summary>
    public DateTime ProcessedAt { get; set; }
}
