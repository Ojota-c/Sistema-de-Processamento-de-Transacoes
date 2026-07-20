using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Valori.Transactions.Application.Transactions.UseCases;
using Valori.Transactions.Domain.Services;

namespace Valori.Transactions.Application;

/// <summary>
/// Registro da composição da camada Application no contêiner de DI.
/// Chamado pela API em Program.cs (Etapa 6).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Serviço de domínio (regra de cálculo) — stateless, seguro como singleton.
        services.AddSingleton<NetValueCalculator>();

        // Validators do FluentValidation deste assembly (ex.: ProcessTransactionRequestValidator).
        // Usamos a sobrecarga por Assembly porque DependencyInjection é uma classe estática
        // (não pode ser argumento de tipo genérico).
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Casos de uso (dependem de repositórios com escopo -> Scoped).
        services.AddScoped<ProcessTransactionHandler>();
        services.AddScoped<ListTransactionsHandler>();

        return services;
    }
}
