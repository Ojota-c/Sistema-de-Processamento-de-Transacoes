using Valori.Transactions.Domain.Services;
using Xunit;

namespace Valori.Transactions.UnitTests.Domain;

/// <summary>
/// Testes da regra de cálculo (coração do sistema). Cobrem os casos de borda D1/D2,
/// a taxa de antecipação e o arredondamento AwayFromZero.
/// </summary>
public sealed class NetValueCalculatorTests
{
    private readonly NetValueCalculator _sut = new();

    // Os fees vêm como double no InlineData (decimal não é permitido em atributos) e são
    // convertidos para decimal no corpo do teste — o cálculo em si é sempre em decimal.
    [Theory(DisplayName = "Com taxa cadastrada: aplica taxa (+ antecipação) e arredonda o desconto (D1)")]
    [InlineData(10000, 0.0230, 0.0150, false, 9770)] // credito/Visa sem antecipação
    [InlineData(10000, 0.0230, 0.0150, true, 9620)]  // com antecipação (soma a antFee)
    [InlineData(100, 0.0250, 0.0000, false, 97)]     // D1: desconto 2,50 -> arredonda p/ 3 (AwayFromZero)
    [InlineData(333, 0.0250, 0.0000, false, 325)]    // D1: desconto 8,325 -> arredonda p/ 8
    [InlineData(10000, 0.0000, 0.0150, true, 9850)]  // taxa 0 CADASTRADA + antecipação -> só a antFee
    [InlineData(10000, 0.0200, 0.0150, false, 9800)] // não-antecipada ignora a antFee
    public void CalculateNetValue_ComTaxaCadastrada_RetornaLiquidoEsperado(
        int value, double fee, double anticipationFee, bool isAnticipated, int expected)
    {
        int result = _sut.CalculateNetValue(value, (decimal)fee, (decimal)anticipationFee, isAnticipated);

        Assert.Equal(expected, result);
    }

    [Theory(DisplayName = "Sem taxa cadastrada (D2): NetValue = 0, independentemente da antecipação")]
    [InlineData(false)]
    [InlineData(true)]
    public void CalculateNetValue_SemTaxaCadastrada_RetornaZero(bool isAnticipated)
    {
        int result = _sut.CalculateNetValue(value: 10000, fee: null, anticipationFee: 0.0150m, isAnticipated: isAnticipated);

        Assert.Equal(0, result);
    }
}
