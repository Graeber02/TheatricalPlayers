using Microsoft.Extensions.DependencyInjection;
using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Infrastructure.Builders;

namespace TheatricalPlayers.Infrastructure.Factories;

public class StatementBuilderFactory
    : IStatementBuilderFactory
{
    private readonly IServiceProvider _provider;

    public StatementBuilderFactory(
        IServiceProvider provider)
    {
        _provider = provider;
    }

    public IStatementBuilder Create(
        StatementFormat format)
    {
        return format switch
        {
            StatementFormat.Text =>
                _provider.GetRequiredService<TextStatementBuilder>(),

            StatementFormat.Xml =>
                _provider.GetRequiredService<XmlStatementBuilder>(),

            _ => throw new NotSupportedException()
        };
    }
}