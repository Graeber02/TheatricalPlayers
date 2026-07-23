using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using Xunit;

namespace TheatricalPlayers.Tests.Domain.Calculators;

public class HistoricalCalculatorTests
{
    [Fact]
    public void Deve_somar_valores_de_tragedia_e_comedia()
    {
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

        var historical = new HistoricalCalculator();
        var tragedy = new TragedyCalculator();
        var comedy = new ComedyCalculator();

        var amount = historical.CalculateAmount(performance, play);

        var expected =
            tragedy.CalculateAmount(performance, play)
            + comedy.CalculateAmount(performance, play);

        Assert.Equal(expected, amount);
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

        var calculator = new HistoricalCalculator();
        var tragedy = new TragedyCalculator();
        var comedy = new ComedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        var expected =
            tragedy.CalculateAmount(performance, play)
            + comedy.CalculateAmount(performance, play);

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

        var calculator = new HistoricalCalculator();
        var tragedy = new TragedyCalculator();
        var comedy = new ComedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        var expected =
            tragedy.CalculateAmount(performance, play)
            + comedy.CalculateAmount(performance, play);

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

        var calculator = new HistoricalCalculator();

        var credits = calculator.CalculateCredits(performance, play);

        Assert.Equal(5, credits);
    }
}