using TheatricalPlayers.Application.Enums;

namespace TheatricalPlayers.Application.Interfaces;

/// <summary>
/// Responsável pela montagem do extrato.
/// </summary>
public interface IStatementBuilder
{
    StatementFormat SupportedFormat { get; }

    void Start(string customer);

    void AddPerformance(
        string playName,
        decimal amount,
        int credits,
        int audience);

    void Finish(decimal total, int credits);

    string Build();
}