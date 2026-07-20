using Microsoft.Extensions.Logging;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Application.Transactions.Dtos;
using Valori.Transactions.Domain.Entities;

namespace Valori.Transactions.Application.Transactions.UseCases;

/// <summary>
/// Caso de uso: listar transações processadas (GET /transactions).
/// Filtros opcionais e combináveis (AND): <c>merchantId</c> e <c>nsu</c> (D11).
/// </summary>
public sealed class ListTransactionsHandler
{
    private readonly IProcessedTransactionRepository _transactions;
    private readonly ILogger<ListTransactionsHandler> _logger;

    public ListTransactionsHandler(
        IProcessedTransactionRepository transactions,
        ILogger<ListTransactionsHandler> logger)
    {
        _transactions = transactions;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TransactionResponse>> HandleAsync(string? merchantId, string? nsu, CancellationToken ct)
    {
        IReadOnlyList<ProcessedTransaction> items = await _transactions.ListAsync(merchantId, nsu, ct);

        _logger.LogInformation(
            "Listagem de transações: {Count} resultado(s) (merchantId={MerchantId}, nsu={Nsu}).",
            items.Count, merchantId, nsu);

        return items.Select(t => t.ToResponse()).ToList();
    }
}
