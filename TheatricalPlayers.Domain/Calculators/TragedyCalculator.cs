using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Domain.Calculators;

public sealed class TragedyCalculator : PerformanceCalculator
{
    public override PlayType SupportedType => PlayType.Tragedy;

    public override decimal CalculateAmount(
        Performance performance,
        Play play)
    {
        var baseAmount = CalculateBaseAmount(play);
        var extraAudience = Math.Max(performance.Audience - 30, 0);

        return baseAmount + extraAudience * 10m;
    }
}