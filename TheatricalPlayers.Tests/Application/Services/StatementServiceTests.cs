using FluentAssertions;
using Moq;
using System.Xml.Linq;
using TheatricalPlayers.Application.DTOs;
using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Application.Services;
using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;
using TheatricalPlayers.Domain.Factories;
using TheatricalPlayers.Domain.Interfaces;
using TheatricalPlayers.Infrastructure.Builders;
using Xunit;

namespace TheatricalPlayers.Tests.Application.Services;

public class StatementServiceTests
{
    private readonly Mock<IPlayRepository> _repository;
    private readonly Mock<IStatementBuilderFactory> _builderFactory;
    private readonly IPerformanceCalculatorFactory _calculatorFactory;
    private readonly StatementService _service;

    public StatementServiceTests()
    {
        _repository = new Mock<IPlayRepository>();
        _builderFactory = new Mock<IStatementBuilderFactory>();

        _builderFactory
            .Setup(factory => factory.Create(StatementFormat.Xml))
            .Returns(() => new XmlStatementBuilder());

        _builderFactory
            .Setup(factory => factory.Create(StatementFormat.Text))
            .Returns(() => new TextStatementBuilder());

        _calculatorFactory = new PerformanceCalculatorFactory(
        [
            new TragedyCalculator(),
            new ComedyCalculator(),
            new HistoricalCalculator()
        ]);

        _service = new StatementService(
            _repository.Object,
            _builderFactory.Object,
            _calculatorFactory);
    }

    [Fact]
    public async Task Deve_gerar_xml_igual_ao_expected()
    {
        ConfigureRepository();

        var request = CreateInvoice();

        var expectedXml = File.ReadAllText(
            Path.Combine(
                AppContext.BaseDirectory,
                "Approval",
                "expected.xml"));

        var xml = await _service.GenerateXmlAsync(request);

        XDocument.Parse(xml)
            .ToString()
            .Should()
            .Be(
                XDocument.Parse(expectedXml)
                    .ToString());
    }

    [Fact]
    public async Task Deve_gerar_extrato_texto_igual_ao_expected()
    {
        ConfigureRepository();

        var request = CreateInvoice();

        var expectedText = File.ReadAllText(
            Path.Combine(
                AppContext.BaseDirectory,
                "Approval",
                "expected.txt"));

        var response = await _service.GenerateStatementAsync(request);

        response.Statement
            .ReplaceLineEndings("\n")
            .Should()
            .Be(
                expectedText.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Deve_gerar_extrato_legado_igual_ao_expected()
    {
        ConfigureRepository();

        var request = CreateLegacyInvoice();

        var expectedText = File.ReadAllText(
            Path.Combine(
                AppContext.BaseDirectory,
                "Approval",
                "legacy.txt"));

        var response = await _service.GenerateStatementAsync(request);

        response.Statement
            .ReplaceLineEndings("\n")
            .Should()
            .Be(
                expectedText.ReplaceLineEndings("\n"));
    }

    private static InvoiceRequest CreateInvoice()
    {
        return new InvoiceRequest
        {
            Customer = "BigCo",
            Performances =
            [
                new PerformanceRequest
                {
                    PlayId = "hamlet",
                    Audience = 55
                },
                new PerformanceRequest
                {
                    PlayId = "as-like",
                    Audience = 35
                },
                new PerformanceRequest
                {
                    PlayId = "othello",
                    Audience = 40
                },
                new PerformanceRequest
                {
                    PlayId = "henry-v",
                    Audience = 20
                },
                new PerformanceRequest
                {
                    PlayId = "john",
                    Audience = 39
                },
                new PerformanceRequest
                {
                    PlayId = "henry-v",
                    Audience = 20
                }
            ]
        };
    }

    private static InvoiceRequest CreateLegacyInvoice()
    {
        return new InvoiceRequest
        {
            Customer = "BigCo",
            Performances =
            [
                new PerformanceRequest
            {
                PlayId = "hamlet",
                Audience = 55
            },
            new PerformanceRequest
            {
                PlayId = "as-like",
                Audience = 35
            },
            new PerformanceRequest
            {
                PlayId = "othello",
                Audience = 40
            }
            ]
        };
    }

    private void ConfigureRepository()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync("hamlet"))
            .ReturnsAsync(
                new Play
                {
                    Id = "hamlet",
                    Name = "Hamlet",
                    Type = PlayType.Tragedy,
                    Lines = 4024
                });

        _repository
            .Setup(repository => repository.GetByIdAsync("as-like"))
            .ReturnsAsync(
                new Play
                {
                    Id = "as-like",
                    Name = "As You Like It",
                    Type = PlayType.Comedy,
                    Lines = 2670
                });

        _repository
            .Setup(repository => repository.GetByIdAsync("othello"))
            .ReturnsAsync(
                new Play
                {
                    Id = "othello",
                    Name = "Othello",
                    Type = PlayType.Tragedy,
                    Lines = 3560
                });

        _repository
            .Setup(repository => repository.GetByIdAsync("henry-v"))
            .ReturnsAsync(
                new Play
                {
                    Id = "henry-v",
                    Name = "Henry V",
                    Type = PlayType.Historical,
                    Lines = 3227
                });

        _repository
            .Setup(repository => repository.GetByIdAsync("john"))
                .ReturnsAsync(
                new Play
                {
                    Id = "john",
                    Name = "King John",
                    Type = PlayType.Historical,
                    Lines = 2648
                });
    }
}