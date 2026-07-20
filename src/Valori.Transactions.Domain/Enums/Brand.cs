namespace Valori.Transactions.Domain.Enums;

/// <summary>
/// Bandeira do cartão.
/// Persistida no banco como texto ('Visa' | 'Mastercard' | 'Elo') — a conversão
/// enum &lt;-&gt; string é feita na Infrastructure.
/// </summary>
public enum Brand
{
    Visa = 1,
    Mastercard = 2,
    Elo = 3
}
