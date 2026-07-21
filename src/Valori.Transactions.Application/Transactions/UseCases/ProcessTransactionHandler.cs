using FluentValidation;
using Microsoft.Extensions.Logging;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Application.Transactions.Dtos;
using Valori.Transactions.Domain.Entities;
using Valori.Transactions.Domain.Enums;
using Valori.Transactions.Domain.Services;

namespace Valori.Transactions.Application.Transactions.UseCases;

/// <summary>
/// Caso de uso: processar uma transação (POST /transactions/process).
/// Orquestra validação -> merchant -> taxa -> cálculo -> persistência, sem regra de negócio própria
/// (o cálculo vive no <see cref="NetValueCalculator"/>).
/// </summary>
public sealed class ProcessTransactionHandler
{
    private readonly IValidator<ProcessTransactionRequest> _validator;
    private readonly IMerchantRepository _merchants;
    private readonly IMerchantFeeRepository _fees;
    private readonly IProcessedTransactionRepository _transactions;
    private readonly NetValueCalculator _calculator;
    private readonly ILogger<ProcessTransactionHandler> _logger;

    public ProcessTransactionHandler(
        IValidator<ProcessTransactionRequest> validator,
        IMerchantRepository merchants,
        IMerchantFeeRepository fees,
        IProcessedTransactionRepository transactions,
        NetValueCalculator calculator,
        ILogger<ProcessTransactionHandler> logger)
    {
        _validator = validator;
        _merchants = merchants;
        _fees = fees;
        _transactions = transactions;
        _calculator = calculator;
        _logger = logger;
    }

    public async Task<Result<TransactionResponse>> HandleAsync(ProcessTransactionRequest request, CancellationToken ct)
    {
        // Validação de entrada (D5/D7). Falha -> ValidationException -> 400 no middleware global (Etapa 6).
        await _validator.ValidateAndThrowAsync(request, ct);

        // D3: merchant inexistente -> resultado NotFound (a API mapeia 404). Sem exceção de fluxo.
        Merchant? merchant = await _merchants.GetByMerchantIdAsync(request.MerchantId, ct);
        if (merchant is null)
        {
            _logger.LogWarning("Merchant inexistente: {MerchantId}. Retornando NotFound (404).", request.MerchantId);
            return Result<TransactionResponse>.MerchantNotFound();
        }

        // Normaliza método/bandeira para a forma canônica (enum). A validação já garantiu que são válidos.
        PaymentEnums.TryParsePaymentMethod(request.PaymentMethod, out PaymentMethod method);
        PaymentEnums.TryParseBrand(request.Brand, out Brand brand);

        // Busca a taxa da combinação; null => sem taxa cadastrada (D2 -> NetValue = 0).
        decimal? fee = await _fees.GetFeeAsync(request.MerchantId, method, brand, ct);
        if (fee is null)
        {
            _logger.LogInformation(
                "Taxa não cadastrada para {MerchantId}/{Method}/{Brand}; NetValue será 0 (D2).",
                request.MerchantId, method, brand);
        }

        // Cálculo do valor líquido (coração da regra — Domain).
        int netValue = _calculator.CalculateNetValue(request.Value, fee, merchant.AnticipationFee, request.IsAnticipated);

        // D9: normaliza a data recebida para UTC antes de persistir. Sem offset (Unspecified),
        // assume-se UTC; com offset/local, converte para UTC. Nunca desloca um valor Unspecified.
        DateTime paymentDateUtc = request.PaymentDate.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(request.PaymentDate, DateTimeKind.Utc)
            : request.PaymentDate.ToUniversalTime();

        var entity = new ProcessedTransaction
        {
            PublicId = Guid.NewGuid(), // identificador público único gerado pelo servidor
            Nsu = request.Nsu,
            MerchantId = request.MerchantId,
            PaymentDate = paymentDateUtc,
            PaymentMethod = method,
            Brand = brand,
            OriginalValue = request.Value,
            NetValue = netValue,
            IsAnticipated = request.IsAnticipated,
            ProcessedAt = DateTime.UtcNow // D8: definido pela aplicação, em UTC.
        };

        ProcessedTransaction saved;
        try
        {
            saved = await _transactions.AddAsync(entity, ct);
        }
        catch (DuplicateTransactionException ex)
        {
            // Colisão (teórica) do PublicId único -> 409 Conflict, sem exceção vazando à API.
            _logger.LogWarning(ex,
                "Colisão de identificador público ao persistir (Nsu={Nsu}, Merchant={MerchantId}).",
                request.Nsu, request.MerchantId);
            return Result<TransactionResponse>.Conflict();
        }

        _logger.LogInformation(
            "Transação processada: Id={Id}, PublicId={PublicId}, Nsu={Nsu}, Merchant={MerchantId}, Original={Original}, Net={Net}, Antecipada={Anticipated}.",
            saved.Id, saved.PublicId, saved.Nsu, saved.MerchantId, saved.OriginalValue, saved.NetValue, saved.IsAnticipated);

        return Result<TransactionResponse>.Success(saved.ToResponse());
    }
}
