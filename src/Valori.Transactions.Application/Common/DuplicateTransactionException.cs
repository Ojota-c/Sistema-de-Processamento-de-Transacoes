namespace Valori.Transactions.Application.Common;

/// <summary>
/// Sinaliza uma colisão de identificador único de transação (ex.: PublicId duplicado)
/// detectada na persistência. É uma exceção da camada Application — a Infrastructure
/// traduz a violação de unicidade do banco para este tipo, sem que a Application
/// dependa do EF Core. O handler a converte em <see cref="ResultStatus.Conflict"/> (HTTP 409).
/// </summary>
public sealed class DuplicateTransactionException : Exception
{
    public DuplicateTransactionException(string message)
        : base(message)
    {
    }

    public DuplicateTransactionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
