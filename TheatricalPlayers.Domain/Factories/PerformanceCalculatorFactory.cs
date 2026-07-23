using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;
using TheatricalPlayers.Domain.Interfaces;

namespace TheatricalPlayers.Domain.Factories;

public sealed class PerformanceCalculatorFactory
    : IPerformanceCalculatorFactory
{
    private readonly IReadOnlyDictionary<PlayType, IPerformanceCalculator>
        _calculators;

    public PerformanceCalculatorFactory(
        IEnumerable<IPerformanceCalculator> calculators)
    {
        _calculators = calculators.ToDictionary(
            calculator => calculator.SupportedType);
    }

    public IPerformanceCalculator Create(Play play)
    {
        if (_calculators.TryGetValue(play.Type, out var calculator))
        {
            return calculator;
        }

        throw new NotSupportedException(
            $"Tipo {play.Type} não suportado.");
    }
}