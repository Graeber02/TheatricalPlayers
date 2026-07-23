using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Domain.Calculators;

public sealed class HistoricalCalculator : PerformanceCalculator
{
    public override PlayType SupportedType => PlayType.Historical;

    public override decimal CalculateAmount(
        Performance performance,
        Play play)
    {
        var baseAmount = CalculateBaseAmount(play);

        var tragedyAmount =
            baseAmount + Math.Max(performance.Audience - 30, 0) * 10m;

        var comedyAmount = baseAmount + performance.Audience * 3m;

        if (performance.Audience > 20)
        {
            comedyAmount += 100m;
            comedyAmount += (performance.Audience - 20) * 5m;
        }

        return tragedyAmount + comedyAmount;
    }
}