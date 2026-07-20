using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Valori.Transactions.Application.Abstractions;
using Valori.Transactions.Infrastructure.Persistence;
using Valori.Transactions.Infrastructure.Repositories;

namespace Valori.Transactions.Infrastructure;

/// <summary>
/// Registro da composição da camada Infrastructure no contêiner de DI.
/// Chamado pela API em Program.cs (Etapa 6).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Connection string lida da configuração (appsettings / User Secrets / variável de ambiente).
        // NÃO é hardcodada; falha cedo e com mensagem clara se estiver ausente.
        string? connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'Default' não configurada. Defina em appsettings.json, " +
                "User Secrets ou na variável de ambiente ConnectionStrings__Default.");
        }

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        // Repositórios (escopo por requisição, como o DbContext).
        services.AddScoped<IMerchantRepository, MerchantRepository>();
        services.AddScoped<IMerchantFeeRepository, MerchantFeeRepository>();
        services.AddScoped<IProcessedTransactionRepository, ProcessedTransactionRepository>();

        return services;
    }
}
