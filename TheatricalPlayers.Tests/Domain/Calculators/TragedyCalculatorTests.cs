using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using Xunit;

namespace TheatricalPlayers.Tests.Domain.Calculators;

public class TragedyCalculatorTests
{
    [Fact]
    public void Deve_retornar_apenas_valor_base_quando_publico_menor_ou_igual_30()
    {
        var play = new Play
        {
            Name = "Hamlet",
            Lines = 3000
        };

        var performance = new Performance
        {
            PlayId = "hamlet",
            Audience = 30
        };

        var calculator = new TragedyCalculator();

        var result = calculator.CalculateAmount(performance, play);

        Assert.Equal(300m, result);
    }

    [Fact]
    public void Deve_adicionar_10_por_espectador_acima_de_30()
    {
        var play = new Play
        {
            Name = "Hamlet",
            Lines = 3000
        };

        var performance = new Performance
        {
            PlayId = "hamlet",
            Audience = 40
        };

        var calculator = new TragedyCalculator();

        var result = calculator.CalculateAmount(performance, play);

        Assert.Equal(400m, result);
    }

    [Fact]
    public void Deve_considerar_1000_linhas_quando_inferior()
    {
        var play = new Play
        {
            Name = "Hamlet",
            Lines = 500
        };

        var performance = new Performance
        {
            Audience = 30
        };

        var calculator = new TragedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(100m, amount);
    }

    [Fact]
    public void Deve_considerar_4000_linhas_quando_superior()
    {
        var play = new Play
        {
            Name = "Hamlet",
            Lines = 6000
        };

        var performance = new Performance
        {
            Audience = 30
        };

        var calculator = new TragedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(400m, amount);
    }

    [Fact]
    public void Deve_adicionar_apenas_10_quando_publico_for_31()
    {
        var play = new Play
        {
            Name = "Hamlet",
            Lines = 3000
        };

        var performance = new Performance
        {
            Audience = 31
        };

        var calculator = new TragedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(310m, amount);
    }

    [Fact]
    public void Nao_deve_adicionar_valor_quando_publico_for_30()
    {
        var play = new Play
        {
            Name = "Hamlet",
            Lines = 3000
        };

        var performance = new Performance
        {
            Audience = 30
        };

        var calculator = new TragedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(300m, amount);
    }
}