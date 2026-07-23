using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using Xunit;

namespace TheatricalPlayers.Tests.Domain.Calculators;

public class HistoricalCalculatorTests
{
    [Fact]
    public void Deve_somar_valores_de_tragedia_e_comedia()
    {
        // Arrange
        var play = new Play
        {
            Name = "Alexander",
            Lines = 3000
        };

        var performance = new Performance
        {
            PlayId = "alexander",
            Audience = 30
        };

        var historical = new HistoricalCalculator(
            performance,
            play);

        var tragedy = new TragedyCalculator(
            performance,
            play);

        var comedy = new ComedyCalculator(
            performance,
            play);

        // Act
        var amount = historical.CalculateAmount();

        // Assert
        Assert.Equal(
            tragedy.CalculateAmount() + comedy.CalculateAmount(),
            amount);
    }

    [Fact]
    public void Deve_respeitar_limite_minimo_de_linhas()
    {
        var play = new Play
        {
            Name = "Alexander",
            Lines = 500
        };

        var performance = new Performance
        {
            Audience = 30
        };

        var calculator = new HistoricalCalculator(
            performance,
            play);

        var amount = calculator.CalculateAmount();

        var expected =
            new TragedyCalculator(performance, play).CalculateAmount()
            + new ComedyCalculator(performance, play).CalculateAmount();

        Assert.Equal(expected, amount);
    }

    [Fact]
    public void Deve_respeitar_limite_maximo_de_linhas()
    {
        var play = new Play
        {
            Name = "Alexander",
            Lines = 6000
        };

        var performance = new Performance
        {
            Audience = 30
        };

        var calculator = new HistoricalCalculator(
            performance,
            play);

        var amount = calculator.CalculateAmount();

        var expected =
            new TragedyCalculator(performance, play).CalculateAmount()
            + new ComedyCalculator(performance, play).CalculateAmount();

        Assert.Equal(expected, amount);
    }

    [Fact]
    public void Deve_retornar_creditos_padrao()
    {
        var play = new Play
        {
            Name = "Alexander",
            Lines = 3000
        };

        var performance = new Performance
        {
            Audience = 35
        };

        var calculator = new HistoricalCalculator(
            performance,
            play);

        var credits = calculator.CalculateCredits();

        Assert.Equal(5, credits);
    }
}