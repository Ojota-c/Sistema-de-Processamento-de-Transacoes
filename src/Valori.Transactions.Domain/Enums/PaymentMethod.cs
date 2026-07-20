namespace Valori.Transactions.Domain.Enums;

/// <summary>
/// Método de pagamento aceito pelo sistema.
/// Persistido no banco como texto ('credito' | 'debito') — a conversão
/// enum &lt;-&gt; string (com a forma canônica do enunciado) é feita na Infrastructure.
/// </summary>
public enum PaymentMethod
{
    Credito = 1,
    Debito = 2
}
