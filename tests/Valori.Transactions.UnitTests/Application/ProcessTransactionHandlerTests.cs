using Microsoft.Extensions.Logging.Abstractions;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Application.Transactions.Dtos;
using Valori.Transactions.Application.Transactions.UseCases;
using Valori.Transactions.Application.Transactions.Validators;
using Valori.Transactions.Domain.Entities;
using Valori.Transactions.Domain.Enums;
using Valori.Transactions.Domain.Services;
using Xunit;

namespace Valori.Transactions.UnitTests.Application;

/// <summary>
/// Testes do caso de uso com repositórios FAKE em memória (sem biblioteca de mock).
/// Usa o validator e o calculador reais.
/// </summary>
public sealed class ProcessTransactionHandlerTests
{
    private static ProcessTransactionHandler CreateHandler(
        Merchant? merchant, decimal? fee, IProcessedTransactionRepository store) =>
        new(
            new ProcessTransactionRequestValidator(),
            new FakeMerchantRepository(merchant),
            new FakeMerchantFeeRepository(fee),
            store,
            new NetValueCalculator(),
            NullLogger<ProcessTransactionHandler>.Instance);

    private static ProcessTransactionRequest Request(
        string merchantId = "M001", string method = "credito", string brand = "Visa",
        int value = 10000, bool isAnticipated = false) =>
        new("NSU001", merchantId, new DateTime(2026, 7, 20, 10, 0, 0, DateTimeKind.Utc), method, brand, value, isAnticipated);

    private static Merchant M001() =>
        new() { Id = 1, MerchantId = "M001", Name = "Padaria Central", AnticipationFee = 0.0150m };

    [Fact(DisplayName = "Merchant inexistente -> Result.MerchantNotFound e nada é persistido (D3)")]
    public async Task Handle_MerchantInexistente_RetornaNotFound()
    {
        var store = new FakeProcessedTransactionRepository();
        var handler = CreateHandler(merchant: null, fee: 0.0230m, store: store);

        Result<TransactionResponse> result = await handler.HandleAsync(Request(merchantId: "M999"), CancellationToken.None);

        Assert.Equal(ResultStatus.MerchantNotFound, result.Status);
        Assert.False(result.IsSuccess);
        Assert.Empty(store.Saved);
    }

    [Fact(DisplayName = "Combinação sem taxa (D2) -> NetValue 0 e transação persistida")]
    public async Task Handle_SemTaxa_PersisteComNetValueZero()
    {
        var store = new FakeProcessedTransactionRepository();
        var handler = CreateHandler(M001(), fee: null, store);

        Result<TransactionResponse> result =
            await handler.HandleAsync(Request(method: "debito", brand: "Visa", value: 10000), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value!.NetValue);
        Assert.Single(store.Saved);
        Assert.Equal(0, store.Saved[0].NetValue);
        Assert.Equal(10000, store.Saved[0].OriginalValue);
    }

    [Fact(DisplayName = "Com taxa -> NetValue calculado, persistido e ProcessedAt em UTC (D8)")]
    public async Task Handle_ComTaxa_PersisteComNetValueCalculado()
    {
        var store = new FakeProcessedTransactionRepository();
        var handler = CreateHandler(M001(), fee: 0.0230m, store);

        Result<TransactionResponse> result =
            await handler.HandleAsync(Request(value: 10000, isAnticipated: false), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(9770, result.Value!.NetValue);
        Assert.Single(store.Saved);
        Assert.Equal(DateTimeKind.Utc, store.Saved[0].ProcessedAt.Kind);
    }

    [Fact(DisplayName = "PublicId (UUID) é gerado não-vazio e único entre transações distintas")]
    public async Task Handle_GeraPublicIdNaoVazioEUnico()
    {
        var store = new FakeProcessedTransactionRepository();
        var handler = CreateHandler(M001(), fee: 0.0230m, store);

        Result<TransactionResponse> r1 = await handler.HandleAsync(Request(), CancellationToken.None);
        Result<TransactionResponse> r2 = await handler.HandleAsync(Request(), CancellationToken.None);

        Assert.NotEqual(Guid.Empty, r1.Value!.PublicId);
        Assert.NotEqual(Guid.Empty, r2.Value!.PublicId);
        Assert.NotEqual(r1.Value!.PublicId, r2.Value!.PublicId);
        // O PublicId retornado é exatamente o que foi persistido.
        Assert.Equal(r1.Value!.PublicId, store.Saved[0].PublicId);
    }

    [Fact(DisplayName = "Colisão de PublicId (repositório lança DuplicateTransactionException) -> Result.Conflict")]
    public async Task Handle_ColisaoDePublicId_RetornaConflict()
    {
        var handler = CreateHandler(M001(), fee: 0.0230m, new ThrowingProcessedTransactionRepository());

        Result<TransactionResponse> result = await handler.HandleAsync(Request(), CancellationToken.None);

        Assert.Equal(ResultStatus.Conflict, result.Status);
        Assert.False(result.IsSuccess);
    }
}

// --- Fakes em memória (escritos à mão, sem biblioteca de mock) --------------

internal sealed class FakeMerchantRepository : IMerchantRepository
{
    private readonly Merchant? _merchant;
    public FakeMerchantRepository(Merchant? merchant) => _merchant = merchant;

    public Task<Merchant?> GetByMerchantIdAsync(string merchantId, CancellationToken ct) =>
        Task.FromResult(_merchant is not null && _merchant.MerchantId == merchantId ? _merchant : null);
}

internal sealed class FakeMerchantFeeRepository : IMerchantFeeRepository
{
    private readonly decimal? _fee;
    public FakeMerchantFeeRepository(decimal? fee) => _fee = fee;

    public Task<decimal?> GetFeeAsync(string merchantId, PaymentMethod method, Brand brand, CancellationToken ct) =>
        Task.FromResult(_fee);
}

internal sealed class FakeProcessedTransactionRepository : IProcessedTransactionRepository
{
    public List<ProcessedTransaction> Saved { get; } = new();

    public Task<ProcessedTransaction> AddAsync(ProcessedTransaction transaction, CancellationToken ct)
    {
        transaction.Id = Saved.Count + 1; // simula o identity do banco
        Saved.Add(transaction);
        return Task.FromResult(transaction);
    }

    public Task<IReadOnlyList<ProcessedTransaction>> ListAsync(string? merchantId, string? nsu, CancellationToken ct)
    {
        IEnumerable<ProcessedTransaction> query = Saved;

        if (!string.IsNullOrWhiteSpace(merchantId))
        {
            query = query.Where(x => x.MerchantId == merchantId);
        }

        if (!string.IsNullOrWhiteSpace(nsu))
        {
            query = query.Where(x => x.Nsu == nsu);
        }

        return Task.FromResult<IReadOnlyList<ProcessedTransaction>>(query.OrderBy(x => x.Id).ToList());
    }
}

// Repositório fake que simula a colisão de PublicId lançando a exceção da Application.
internal sealed class ThrowingProcessedTransactionRepository : IProcessedTransactionRepository
{
    public Task<ProcessedTransaction> AddAsync(ProcessedTransaction transaction, CancellationToken ct) =>
        throw new DuplicateTransactionException("Colisão simulada de PublicId.");

    public Task<IReadOnlyList<ProcessedTransaction>> ListAsync(string? merchantId, string? nsu, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ProcessedTransaction>>(new List<ProcessedTransaction>());
}
