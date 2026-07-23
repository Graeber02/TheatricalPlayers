using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;
using TheatricalPlayers.Domain.Interfaces;

namespace TheatricalPlayers.Domain.Calculators;

public abstract class PerformanceCalculator : IPerformanceCalculator
{
    public abstract PlayType SupportedType { get; }

    protected static decimal CalculateBaseAmount(Play play)
    {
        var lines = Math.Clamp(play.Lines, 1000, 4000);
        return lines / 10m;
    }

    public virtual int CalculateCredits(
        Performance performance,
        Play play)
    {
        return Math.Max(performance.Audience - 30, 0);
    }

    public abstract decimal CalculateAmount(
        Performance performance,
        Play play);
}