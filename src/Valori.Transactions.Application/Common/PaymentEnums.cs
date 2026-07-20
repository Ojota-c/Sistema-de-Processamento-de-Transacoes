using Valori.Transactions.Domain.Enums;

namespace Valori.Transactions.Application.Common;

/// <summary>
/// Conversões entre as strings de entrada/saída da API e os enums de domínio.
/// Entrada aceita case-insensitive; saída na forma canônica do enunciado (decisão D6).
/// Fonte única da verdade dessa conversão (reutilizada pela Infrastructure na Etapa 5).
/// </summary>
public static class PaymentEnums
{
    /// <summary>Tenta converter texto -> <see cref="PaymentMethod"/> (case-insensitive).</summary>
    public static bool TryParsePaymentMethod(string? value, out PaymentMethod method)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "credito": method = PaymentMethod.Credito; return true;
            case "debito":  method = PaymentMethod.Debito;  return true;
            default:        method = default; return false;
        }
    }

    /// <summary>Tenta converter texto -> <see cref="Brand"/> (case-insensitive).</summary>
    public static bool TryParseBrand(string? value, out Brand brand)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "visa":       brand = Brand.Visa;       return true;
            case "mastercard": brand = Brand.Mastercard; return true;
            case "elo":        brand = Brand.Elo;        return true;
            default:           brand = default; return false;
        }
    }

    /// <summary>Forma canônica de <see cref="PaymentMethod"/> ('credito' | 'debito').</summary>
    public static string ToCanonicalString(this PaymentMethod method) => method switch
    {
        PaymentMethod.Credito => "credito",
        PaymentMethod.Debito  => "debito",
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Método de pagamento desconhecido.")
    };

    /// <summary>Forma canônica de <see cref="Brand"/> ('Visa' | 'Mastercard' | 'Elo').</summary>
    public static string ToCanonicalString(this Brand brand) => brand switch
    {
        Brand.Visa       => "Visa",
        Brand.Mastercard => "Mastercard",
        Brand.Elo        => "Elo",
        _ => throw new ArgumentOutOfRangeException(nameof(brand), brand, "Bandeira desconhecida.")
    };
}
