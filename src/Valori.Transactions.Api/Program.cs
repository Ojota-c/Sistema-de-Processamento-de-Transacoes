using Microsoft.OpenApi.Models;
using Valori.Transactions.Api.Middleware;
using Valori.Transactions.Application;
using Valori.Transactions.Infrastructure;

// ============================================================================
// Composition Root da API.
// Regra de dependência (Clean Architecture): a API só orquestra e injeta;
// nenhuma regra de negócio vive aqui.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// --- Serviços -------------------------------------------------------------
// FluentValidation é a fonte de validação: suprime o [Required] implícito de
// reference types não-anuláveis para não competir com os validators.
builder.Services.AddControllers(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

// Camadas da aplicação.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Swagger / OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Valori - Sistema de Processamento de Transacoes",
        Version = "v1",
        Description = "API para processar e listar transacoes de estabelecimentos (merchants)."
    });
});

var app = builder.Build();

// --- Pipeline HTTP --------------------------------------------------------
// Middleware global de erros bem no início: captura exceções de tudo abaixo dele
// e responde sempre em ProblemDetails (RFC 7807).
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger apenas em Development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Liveness simples (não depende do banco).
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapControllers();

app.Run();

// Torna a classe Program pública para eventuais testes de integração (WebApplicationFactory<Program>).
public partial class Program { }
