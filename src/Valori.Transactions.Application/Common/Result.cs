namespace Valori.Transactions.Application.Common;

/// <summary>Resultado possível de um caso de uso (sem usar exceções para controle de fluxo).</summary>
public enum ResultStatus
{
    Success,
    MerchantNotFound,
    Conflict
}

/// <summary>
/// Resultado simples de caso de uso, diferenciando Sucesso de MerchantNotFound (D3).
/// A API mapeia <see cref="ResultStatus.MerchantNotFound"/> para HTTP 404 sem depender de exceções.
/// </summary>
/// <typeparam name="T">Tipo do valor em caso de sucesso.</typeparam>
public sealed class Result<T>
{
    public ResultStatus Status { get; }
    public T? Value { get; }

    public bool IsSuccess => Status == ResultStatus.Success;

    private Result(ResultStatus status, T? value)
    {
        Status = status;
        Value = value;
    }

    public static Result<T> Success(T value) => new(ResultStatus.Success, value);

    public static Result<T> MerchantNotFound() => new(ResultStatus.MerchantNotFound, default);

    public static Result<T> Conflict() => new(ResultStatus.Conflict, default);
}
