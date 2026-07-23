using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Factories;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Tests.Domain.Factories;

public class PerformanceCalculatorFactoryTests
{
    [Theory]
    [InlineData(PlayType.Tragedy, typeof(TragedyCalculator))]
    [InlineData(PlayType.Comedy, typeof(ComedyCalculator))]
    [InlineData(PlayType.Historical, typeof(HistoricalCalculator))]
    public void Deve_retornar_calculator_do_genero_da_peca(
        PlayType type,
        Type expectedType)
    {
        var factory = new PerformanceCalculatorFactory(
        [
            new TragedyCalculator(),
            new ComedyCalculator(),
            new HistoricalCalculator()
        ]);

        var calculator = factory.Create(new Play { Type = type });

        Assert.IsType(expectedType, calculator);
    }
}