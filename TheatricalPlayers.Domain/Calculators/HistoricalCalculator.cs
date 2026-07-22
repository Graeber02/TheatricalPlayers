using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Domain.Calculators;

// Calculadora de peças históricas.
public class HistoricalCalculator : PerformanceCalculator
{
    public HistoricalCalculator(
        Performance performance,
        Play play)
        : base(performance, play)
    {
    }

    public override decimal CalculateAmount()
    {
        var tragedy =
            new TragedyCalculator(
                Performance,
                Play);

        var comedy =
            new ComedyCalculator(
                Performance,
                Play);

        return tragedy.CalculateAmount()
            + comedy.CalculateAmount();
    }

    public override int CalculateCredits()
    {
        return new ComedyCalculator(
            Performance,
            Play)
            .CalculateCredits();
    }
}