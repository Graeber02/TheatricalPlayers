using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Application.Interfaces;

namespace TheatricalPlayers.Infrastructure.Factories;

public sealed class StatementBuilderFactory : IStatementBuilderFactory
{
    private readonly IReadOnlyDictionary<StatementFormat, IStatementBuilder>
        _builders;

    public StatementBuilderFactory(
        IEnumerable<IStatementBuilder> builders)
    {
        _builders = builders.ToDictionary(
            builder => builder.SupportedFormat);
    }

    public IStatementBuilder Create(StatementFormat format)
    {
        if (_builders.TryGetValue(format, out var builder))
        {
            return builder;
        }

        throw new NotSupportedException(
            $"Formato {format} não suportado.");
    }
}