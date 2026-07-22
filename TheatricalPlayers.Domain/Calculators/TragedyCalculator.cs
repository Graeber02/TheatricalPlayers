using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Domain.Calculators;


/// <summary>
/// Calculadora de Tragédia.
/// </summary>
public class TragedyCalculator : PerformanceCalculator
{
    public TragedyCalculator(
        Performance performance,
        Play play)
        : base(performance, play)
    {
    }

    public override decimal CalculateAmount()
    {
        decimal amount = BaseAmount;

        //if (Performance.Audience > 30)
        //{
        //    amount += (Performance.Audience - 30) * 10m;
        //}
        //ajuste regra de negocio mais evidente sem depender de if
        var extraAudience =
            Math.Max(Performance.Audience - 30, 0);

        amount += extraAudience * 10m;

        return amount;
    }
}