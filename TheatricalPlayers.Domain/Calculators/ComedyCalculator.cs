using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Domain.Calculators;

/// <summary>
/// Calculadora responsável pelas regras de cobrança e créditos das peças de comédia.
/// </summary>
public class ComedyCalculator : PerformanceCalculator
{
    private const decimal AudiencePrice = 3m;
    private const decimal ExtraAudiencePrice = 5m;
    private const decimal ExtraCharge = 100m;

    private const int AudienceLimit = 20;

    public ComedyCalculator(
        Performance performance,
        Play play)
        : base(performance, play)
    {
    }

    /// <summary>
    /// Calcula o valor da apresentação de comédia.
    /// </summary>
    public override decimal CalculateAmount()
    {
        decimal amount = BaseAmount;

        // Valor de R$ 3,00 por espectador
        amount += Performance.Audience * AudiencePrice;

        // Acréscimos para plateias acima de 20 espectadores
        if (Performance.Audience > AudienceLimit)
        {
            amount += ExtraCharge;

            amount +=
                (Performance.Audience - AudienceLimit)
                * ExtraAudiencePrice;
        }

        return amount;
    }

    /// <summary>
    /// Calcula os créditos da apresentação.
    /// </summary>
    public override int CalculateCredits()
    {
        // Créditos padrão (1 por espectador acima de 30)
        int audienceCredits = base.CalculateCredits();

        // Bônus exclusivo da comédia
        int comedyBonusCredits =
            Performance.Audience / 5;

        return audienceCredits + comedyBonusCredits;
    }
}