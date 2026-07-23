using System.Globalization;
using System.Text;
using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Application.Interfaces;

namespace TheatricalPlayers.Infrastructure.Builders;

/// <summary>
/// Responsável pela geração do extrato em texto.
/// </summary>
public class TextStatementBuilder : IStatementBuilder
{
    private readonly StringBuilder _builder = new();

    private readonly CultureInfo _culture =
        new("en-US");
    public StatementFormat SupportedFormat => StatementFormat.Text;

    public void Start(string customer)
    {
        _builder.AppendLine($"Statement for {customer}");
    }

    public void AddPerformance(
        string playName,
        decimal amount,
        int credits,
        int audience)
    {
        _builder.AppendLine(
            $"  {playName}: {amount.ToString("C", _culture)} ({audience} seats)");
    }

    public void Finish(
        decimal total,
        int credits)
    {
        _builder.AppendLine(
            $"Amount owed is {total.ToString("C", _culture)}");

        _builder.AppendLine(
            $"You earned {credits} credits");
    }

    public string Build()
    {
        return _builder.ToString();
    }
}