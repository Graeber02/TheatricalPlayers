using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;
using TheatricalPlayers.Domain.Interfaces;

namespace TheatricalPlayers.Domain.Factories;

// Responsável por criar o Calculator correto.
public static class PerformanceCalculatorFactory
{
    public static IPerformanceCalculator Create(
        Performance performance,
        Play play)
    {
        return play.Type switch
        {
            PlayType.Tragedy =>
                new TragedyCalculator(
                    performance,
                    play),

            PlayType.Comedy =>
                new ComedyCalculator(
                    performance,
                    play),

            PlayType.Historical =>
                new HistoricalCalculator(
                    performance,
                    play),

            _ =>
                throw new NotSupportedException(
                    $"Tipo {play.Type} não suportado.")
        };
    }
}