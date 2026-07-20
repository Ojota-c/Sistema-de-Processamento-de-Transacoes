namespace Valori.Transactions.Domain.Services;

/// <summary>
/// Serviço de domínio responsável pelo cálculo do valor líquido de uma transação.
/// É o coração da regra de negócio e não possui nenhuma dependência de infraestrutura.
///
/// <para>Regra (CLAUDE.md, seção 4):</para>
/// <code>valorLiquido = value - arredondar(value * (taxa + taxaAntecipacao))</code>
/// onde:
/// <list type="bullet">
///   <item><description><c>value</c>: valor bruto em CENTAVOS inteiros (esperado positivo).</description></item>
///   <item><description><c>taxa</c>: taxa da combinação (merchant + método + bandeira).</description></item>
///   <item><description><c>taxaAntecipacao</c>: taxa de antecipação do merchant, aplicada só se antecipada.</description></item>
/// </list>
///
/// <para>
/// Precisão financeira: todos os cálculos intermediários são feitos em <see cref="decimal"/>;
/// nunca em <see cref="double"/>/<see cref="float"/>.
/// </para>
/// </summary>
public sealed class NetValueCalculator
{
    /// <summary>
    /// Calcula o valor líquido (em centavos) a ser repassado ao estabelecimento.
    /// </summary>
    /// <param name="value">
    /// Valor bruto em centavos. Espera-se positivo — a validação de entrada (D7) é
    /// responsabilidade da camada de aplicação, não deste cálculo.
    /// </param>
    /// <param name="fee">
    /// Taxa da combinação (merchant + método + bandeira), como fração decimal.
    /// <c>null</c> significa explicitamente que NÃO há taxa cadastrada para a combinação e,
    /// nesse caso, o valor líquido é <c>0</c> (decisão D2). Já um valor <c>0m</c> representa
    /// uma taxa cadastrada igual a zero — semanticamente diferente de "sem taxa".
    /// </param>
    /// <param name="anticipationFee">Taxa de antecipação do merchant (fração decimal).</param>
    /// <param name="isAnticipated">Quando verdadeiro, soma a taxa de antecipação à taxa base.</param>
    /// <returns>Valor líquido em centavos inteiros. Retorna <c>0</c> quando não há taxa cadastrada (D2).</returns>
    public int CalculateNetValue(int value, decimal? fee, decimal anticipationFee, bool isAnticipated)
    {
        // D2: sem taxa cadastrada para a combinação -> valor líquido é zero.
        // O tipo decimal? torna esse caso explícito na assinatura (null != 0m),
        // para o chamador não precisar adivinhar.
        if (fee is null)
        {
            return 0;
        }

        // A taxa de antecipação só entra na fórmula quando a transação é antecipada.
        decimal effectiveAnticipationFee = isAnticipated ? anticipationFee : 0m;

        // Taxa total aplicada sobre o valor bruto.
        decimal totalRate = fee.Value + effectiveAnticipationFee;

        // D1: o DESCONTO é calculado em decimal e arredondado para centavos inteiros
        // com MidpointRounding.AwayFromZero; o líquido é (value - descontoArredondado).
        // Isso mantém desconto e líquido inteiros, consistentes e sem viés de arredondamento.
        decimal rawDiscount = value * totalRate;
        int discount = (int)Math.Round(rawDiscount, MidpointRounding.AwayFromZero);

        return value - discount;
    }
}
