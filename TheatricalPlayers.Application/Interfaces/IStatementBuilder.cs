using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Application.Interfaces;

/// <summary>
/// Responsável pela montagem do extrato.
/// </summary>
public interface IStatementBuilder
{
    void Start(string customer);

    void AddPerformance(
        string playName,
        decimal amount,
        int credits,
        int audience);

    void Finish(
        decimal total,
        int credits);

    string Build();
}