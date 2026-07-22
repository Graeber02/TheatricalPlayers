using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Domain.Calculators;

public class ComedyCalculator : PerformanceCalculator
{
    public ComedyCalculator(
        Performance performance,
        Play play)
        : base(performance, play)
    {
    }

    public override decimal CalculateAmount()
    {
        decimal amount = BaseAmount;

        amount += Performance.Audience * 3m;

        if (Performance.Audience > 20)
        {
            amount += 100m;
            amount += (Performance.Audience - 20) * 5m;
        }

        return amount;
    }

    public override int CalculateCredits()
    {
        //return base.CalculateCredits()
        //     + (Performance.Audience / 5);

        //var comedyBonus = Performance.Audience / 5;

        //return base.CalculateCredits()
        //       + comedyBonus;

        int baseCredits = base.CalculateCredits();

        int comedyCredits = Performance.Audience / 5;

        return baseCredits + comedyCredits;
    }
}