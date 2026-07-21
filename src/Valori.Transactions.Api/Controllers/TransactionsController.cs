using Microsoft.AspNetCore.Mvc;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Application.Transactions.Dtos;
using Valori.Transactions.Application.Transactions.UseCases;

namespace Valori.Transactions.Api.Controllers;

/// <summary>Endpoints de processamento e listagem de transações.</summary>
[ApiController]
[Route("transactions")]
[Produces("application/json")]
public sealed class TransactionsController : ControllerBase
{
    private readonly ProcessTransactionHandler _processHandler;
    private readonly ListTransactionsHandler _listHandler;

    public TransactionsController(ProcessTransactionHandler processHandler, ListTransactionsHandler listHandler)
    {
        _processHandler = processHandler;
        _listHandler = listHandler;
    }

    /// <summary>Processa uma transação (calcula o valor líquido) e persiste o resultado.</summary>
    /// <response code="201">Transação processada e persistida.</response>
    /// <response code="400">Requisição inválida (falha de validação).</response>
    /// <response code="404">Merchant informado não existe.</response>
    /// <response code="409">Conflito no identificador público único (UUID) da transação.</response>
    [HttpPost("process")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Process([FromBody] ProcessTransactionRequest request, CancellationToken ct)
    {
        Result<TransactionResponse> result = await _processHandler.HandleAsync(request, ct);

        // D3: merchant inexistente -> 404 ProblemDetails (sem exceção de fluxo).
        if (result.Status == ResultStatus.MerchantNotFound)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Merchant não encontrado.",
                detail: $"Merchant '{request.MerchantId}' não encontrado.");
        }

        // Colisão (teórica) do identificador público único (UUID) -> 409 Conflict.
        if (result.Status == ResultStatus.Conflict)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflito de identificador.",
                detail: "Já existe uma transação com o identificador (UUID) informado.");
        }

        TransactionResponse response = result.Value!;

        // Location aponta para a consulta que localiza exatamente esta transação.
        string location =
            $"/transactions?merchantId={Uri.EscapeDataString(response.MerchantId)}&nsu={Uri.EscapeDataString(response.Nsu)}";

        return Created(location, response);
    }

    /// <summary>Lista transações processadas. Filtros opcionais e combináveis (AND).</summary>
    /// <response code="200">Lista de transações (array vazio quando não há resultados).</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TransactionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> List(
        [FromQuery] string? merchantId,
        [FromQuery] string? nsu,
        CancellationToken ct)
    {
        IReadOnlyList<TransactionResponse> items = await _listHandler.HandleAsync(merchantId, nsu, ct);
        return Ok(items);
    }
}
