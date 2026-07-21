using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Valori.Transactions.Infrastructure.Persistence.Converters;

/// <summary>
/// Converter de <see cref="DateTime"/> que, na LEITURA do banco, marca <c>Kind=Utc</c>
/// (via <see cref="DateTime.SpecifyKind"/>) e, na ESCRITA, passa o valor sem alteração.
/// Como o SQL Server (datetime2) não guarda o <c>Kind</c>, a leitura viria como
/// <c>Unspecified</c> e o JSON sairia sem o sufixo 'Z'. Este converter garante que
/// as datas sejam serializadas em ISO 8601 UTC ('Z') de forma consistente (decisão D9).
/// </summary>
public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(
            v => v,                                          // escrita: sem alterar o valor
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc))  // leitura: marca como UTC
    {
    }
}
