using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Domain.Calculators;

public sealed class ComedyCalculator : PerformanceCalculator
{
    public override PlayType SupportedType => PlayType.Comedy;

    public override decimal CalculateAmount(
        Performance performance,
        Play play)
    {
        var amount = CalculateBaseAmount(play);
        amount += performance.Audience * 3m;

        if (performance.Audience > 20)
        {
            amount += 100m;
            amount += (performance.Audience - 20) * 5m;
        }

        return amount;
    }

    public override int CalculateCredits(
        Performance performance,
        Play play)
    {
        return base.CalculateCredits(performance, play)
             + performance.Audience / 5;
    }
}