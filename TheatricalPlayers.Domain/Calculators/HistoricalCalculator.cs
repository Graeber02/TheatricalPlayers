using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Domain.Calculators;

/// <summary>
/// Calculadora responsável pelas peças históricas.
/// O valor corresponde à soma dos cálculos de Tragédia e Comédia.
/// </summary>
public class HistoricalCalculator : PerformanceCalculator
{
    public HistoricalCalculator(
        Performance performance,
        Play play)
        : base(performance, play)
    {
    }

    /// <summary>
    /// Valor = Tragédia + Comédia.
    /// </summary>
    public override decimal CalculateAmount()
    {
        var tragedyCalculator = new TragedyCalculator(
            Performance,
            Play);

        var comedyCalculator = new ComedyCalculator(
            Performance,
            Play);

        return tragedyCalculator.CalculateAmount()
             + comedyCalculator.CalculateAmount();
    }

    /// <summary>
    /// Créditos padrão.
    /// Apenas peças de comédia recebem bônus.
    /// </summary>
    public override int CalculateCredits()
    {
        return base.CalculateCredits();
    }
}