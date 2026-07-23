using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using Xunit;

namespace TheatricalPlayers.Tests.Domain.Calculators;

public class ComedyCalculatorTests
{
    #region Happy Path

    [Fact]
    public void Deve_calcular_valor_quando_publico_igual_20()
    {
        // Arrange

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        // Act

        var amount = calculator.CalculateAmount();

        // Assert

        // Base = 300
        // Público = 20 * 3 = 60
        // Total = 360

        Assert.Equal(360m, amount);
    }

    [Fact]
    public void Deve_calcular_valor_quando_publico_maior_20()
    {
        // Arrange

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        // Act

        var amount = calculator.CalculateAmount();

        // Assert

        // Base = 300
        // Público = 75
        // Extra = 100
        // (25-20)=5 *5 =25
        // Total = 500

        Assert.Equal(500m, amount);
    }

    #endregion

    #region Boundary Tests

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        var amount = calculator.CalculateAmount();

        // Base =100
        // Público =60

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        var amount = calculator.CalculateAmount();

        // Base=400
        // Público=60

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        var amount = calculator.CalculateAmount();

        // Base=300
        // Público=63
        // Extra=100
        // ExtraPessoa=5

        Assert.Equal(468m, amount);
    }

    #endregion

    #region Credits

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        var credits = calculator.CalculateCredits();

        // Base =0
        // Bônus =30/5=6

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        var credits = calculator.CalculateCredits();

        // Base =5
        // Bônus =7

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

        var calculator = new ComedyCalculator(
            performance,
            play);

        var credits = calculator.CalculateCredits();

        //24/5=4

        Assert.Equal(4, credits);
    }

    #endregion
}