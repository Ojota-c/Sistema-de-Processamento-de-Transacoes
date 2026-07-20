using Microsoft.OpenApi.Models;

// ============================================================================
// Composition Root da API (Etapa 2 - scaffold/boot).
// Nesta etapa a API sobe "vazia": ainda nao ha controllers nem dependencias
// de Application/Infrastructure registradas. Esses registros (AddApplication /
// AddInfrastructure, DbContext, casos de uso, middleware de erros) entram nas
// etapas seguintes do roadmap. Aqui garantimos apenas: build OK + Swagger no ar.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// --- Servicos -------------------------------------------------------------
// A API e baseada em controllers (TransactionsController chega na Etapa 6).
builder.Services.AddControllers();

// Swagger / OpenAPI (documentacao interativa da API).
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
// Swagger exposto apenas em ambiente de desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

// Torna a classe Program publica para permitir testes de integracao
// (WebApplicationFactory<Program>) em etapas futuras, se necessario.
public partial class Program { }
