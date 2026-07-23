using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using Xunit;

namespace TheatricalPlayers.Tests.Domain.Calculators;

public class ComedyCalculatorTests
{
    [Fact]
    public void Deve_calcular_valor_quando_publico_igual_20()
    {
        var play = new Play
        {
            Name = "As You Like It",
            Lines = 3000
        };

        var performance = new Performance
        {
            PlayId = "as-like",
            Audience = 20
        };

        var calculator = new ComedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(360m, amount);
    }

    [Fact]
    public void Deve_calcular_valor_quando_publico_maior_20()
    {
        var play = new Play
        {
            Name = "As You Like It",
            Lines = 3000
        };

        var performance = new Performance
        {
            PlayId = "as-like",
            Audience = 25
        };

        var calculator = new ComedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(500m, amount);
    }

    [Fact]
    public void Deve_considerar_1000_linhas_quando_menor()
    {
        var play = new Play
        {
            Name = "Comedy",
            Lines = 500
        };

        var performance = new Performance
        {
            Audience = 20
        };

        var calculator = new ComedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(160m, amount);
    }

    [Fact]
    public void Deve_considerar_4000_linhas_quando_maior()
    {
        var play = new Play
        {
            Name = "Comedy",
            Lines = 6000
        };

        var performance = new Performance
        {
            Audience = 20
        };

        var calculator = new ComedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(460m, amount);
    }

    [Fact]
    public void Deve_adicionar_apenas_105_quando_publico_21()
    {
        var play = new Play
        {
            Name = "Comedy",
            Lines = 3000
        };

        var performance = new Performance
        {
            Audience = 21
        };

        var calculator = new ComedyCalculator();

        var amount = calculator.CalculateAmount(performance, play);

        Assert.Equal(468m, amount);
    }

    [Fact]
    public void Deve_retornar_apenas_bonus_comedia_quando_publico_30()
    {
        var play = new Play
        {
            Name = "Comedy",
            Lines = 3000
        };

        var performance = new Performance
        {
            Audience = 30
        };

        var calculator = new ComedyCalculator();

        var credits = calculator.CalculateCredits(performance, play);

        Assert.Equal(6, credits);
    }

    [Fact]
    public void Deve_retornar_creditos_base_e_bonus()
    {
        var play = new Play
        {
            Name = "Comedy",
            Lines = 3000
        };

        var performance = new Performance
        {
            Audience = 35
        };

        var calculator = new ComedyCalculator();

        var credits = calculator.CalculateCredits(performance, play);

        Assert.Equal(12, credits);
    }

    [Fact]
    public void Deve_arredondar_bonus_para_baixo()
    {
        var play = new Play
        {
            Name = "Comedy",
            Lines = 3000
        };

        var performance = new Performance
        {
            Audience = 24
        };

        var calculator = new ComedyCalculator();

        var credits = calculator.CalculateCredits(performance, play);

        Assert.Equal(4, credits);
    }
}