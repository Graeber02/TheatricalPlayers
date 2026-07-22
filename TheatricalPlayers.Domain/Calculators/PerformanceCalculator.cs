using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Interfaces;

namespace TheatricalPlayers.Domain.Calculators;

// Classe base responsável pelos cálculos comuns.
public abstract class PerformanceCalculator : IPerformanceCalculator
{
    protected readonly Performance Performance;
    protected readonly Play Play;

    protected PerformanceCalculator(
        Performance performance,
        Play play)
    {
        Performance = performance;
        Play = play;
    }

    // Valor base da peça.
    // linhas / 10
    // limitado entre 1000 e 4000.
    protected decimal BaseAmount
    {
        get
        {
            var lines = Math.Clamp(Play.Lines, 1000, 4000);

            return lines / 10m;
        }
    }

    public virtual int CalculateCredits()
    {
        return Math.Max(Performance.Audience - 30, 0);
    }

    public abstract decimal CalculateAmount();
}