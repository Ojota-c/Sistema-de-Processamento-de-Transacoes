using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Valori.Transactions.Api.Middleware;

/// <summary>
/// Middleware global de tratamento de exceções. SEMPRE responde em ProblemDetails
/// (RFC 7807) e NUNCA vaza stack trace ao cliente.
/// <list type="bullet">
///   <item><description><see cref="ValidationException"/> (FluentValidation) -> 400 ValidationProblemDetails.</description></item>
///   <item><description>Qualquer outra exceção -> 500 ProblemDetails genérico (detalhe logado, não exposto).</description></item>
/// </list>
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validação falhou em {Method} {Path}.", context.Request.Method, context.Request.Path);
            await WriteValidationProblemAsync(context, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado em {Method} {Path}.", context.Request.Method, context.Request.Path);
            await WriteServerErrorAsync(context);
        }
    }

    private static Task WriteValidationProblemAsync(HttpContext context, ValidationException ex)
    {
        // Agrupa as falhas por campo (em camelCase, casando com o JSON) -> lista de mensagens.
        Dictionary<string, string[]> errors = ex.Errors
            .GroupBy(e => ToCamelCase(e.PropertyName))
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Um ou mais erros de validação ocorreram.",
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            Instance = context.Request.Path
        };

        return WriteAsync(context, problem, StatusCodes.Status400BadRequest);
    }

    private static Task WriteServerErrorAsync(HttpContext context)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Ocorreu um erro inesperado ao processar a requisição.",
            Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
            Instance = context.Request.Path
            // Detail intencionalmente omitido: não expor mensagem/stack trace ao cliente.
        };

        return WriteAsync(context, problem, StatusCodes.Status500InternalServerError);
    }

    private static async Task WriteAsync(HttpContext context, ProblemDetails problem, int statusCode)
    {
        if (context.Response.HasStarted)
        {
            // Resposta já iniciada: não há como reescrever com ProblemDetails.
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        // Serializa pelo tipo em runtime para incluir os membros de ValidationProblemDetails (errors).
        string json = JsonSerializer.Serialize(problem, problem.GetType(), JsonOptions);
        await context.Response.WriteAsync(json);
    }

    private static string ToCamelCase(string name)
    {
        if (string.IsNullOrEmpty(name) || char.IsLower(name[0]))
        {
            return name;
        }

        return char.ToLowerInvariant(name[0]) + name[1..];
    }
}
