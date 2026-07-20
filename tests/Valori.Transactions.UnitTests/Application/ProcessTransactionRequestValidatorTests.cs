using Valori.Transactions.Application.Transactions.Dtos;
using Valori.Transactions.Application.Transactions.Validators;
using Xunit;

namespace Valori.Transactions.UnitTests.Application;

/// <summary>Testes das regras de validação de entrada (D5/D7).</summary>
public sealed class ProcessTransactionRequestValidatorTests
{
    private readonly ProcessTransactionRequestValidator _validator = new();

    private static ProcessTransactionRequest ValidRequest(
        string nsu = "NSU001",
        string merchantId = "M001",
        string method = "credito",
        string brand = "Visa",
        int value = 10000,
        bool isAnticipated = false) =>
        new(nsu, merchantId, new DateTime(2026, 7, 20, 10, 0, 0, DateTimeKind.Utc), method, brand, value, isAnticipated);

    [Fact(DisplayName = "Request válido não produz erros")]
    public void Validate_RequestValido_SemErros()
    {
        var result = _validator.Validate(ValidRequest());

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory(DisplayName = "PaymentMethod é aceito case-insensitive")]
    [InlineData("credito")]
    [InlineData("CREDITO")]
    [InlineData("Debito")]
    public void Validate_PaymentMethodCaseInsensitive_Valido(string method)
    {
        Assert.True(_validator.Validate(ValidRequest(method: method)).IsValid);
    }

    [Theory(DisplayName = "Brand é aceita case-insensitive")]
    [InlineData("Visa")]
    [InlineData("visa")]
    [InlineData("MASTERCARD")]
    [InlineData("elo")]
    public void Validate_BrandCaseInsensitive_Valido(string brand)
    {
        Assert.True(_validator.Validate(ValidRequest(brand: brand)).IsValid);
    }

    [Fact(DisplayName = "PaymentMethod inválido gera erro no campo PaymentMethod")]
    public void Validate_PaymentMethodInvalido_Erro()
    {
        var result = _validator.Validate(ValidRequest(method: "pix"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ProcessTransactionRequest.PaymentMethod));
    }

    [Fact(DisplayName = "Brand inválida gera erro no campo Brand")]
    public void Validate_BrandInvalida_Erro()
    {
        var result = _validator.Validate(ValidRequest(brand: "Amex"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ProcessTransactionRequest.Brand));
    }

    [Theory(DisplayName = "Value não-positivo (0 ou negativo) gera erro no campo Value (D7)")]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10000)]
    public void Validate_ValueNaoPositivo_Erro(int value)
    {
        var result = _validator.Validate(ValidRequest(value: value));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ProcessTransactionRequest.Value));
    }

    [Fact(DisplayName = "Nsu vazio gera erro no campo Nsu")]
    public void Validate_NsuVazio_Erro()
    {
        var result = _validator.Validate(ValidRequest(nsu: ""));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ProcessTransactionRequest.Nsu));
    }

    [Fact(DisplayName = "MerchantId vazio gera erro no campo MerchantId")]
    public void Validate_MerchantIdVazio_Erro()
    {
        var result = _validator.Validate(ValidRequest(merchantId: ""));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ProcessTransactionRequest.MerchantId));
    }
}
