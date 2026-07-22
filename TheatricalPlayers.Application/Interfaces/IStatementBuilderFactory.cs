using TheatricalPlayers.Application.Enums;

namespace TheatricalPlayers.Application.Interfaces;

public interface IStatementBuilderFactory
{
    IStatementBuilder Create(
        StatementFormat format);
}