using FluentAssertions;
using Moq;
using System.Xml.Linq;
using TheatricalPlayers.Application.DTOs;
using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Application.Services;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;
using TheatricalPlayers.Infrastructure.Builders;
using Xunit;

namespace TheatricalPlayers.Tests.Application.Services;

public class StatementServiceTests
{
    private readonly Mock<IPlayRepository> _repository;

    private readonly Mock<IStatementBuilderFactory> _builderFactory;

    private readonly StatementService _service;

    public StatementServiceTests()
    {
        _repository = new Mock<IPlayRepository>();

        _builderFactory = new Mock<IStatementBuilderFactory>();

        _builderFactory
            .Setup(x => x.Create(StatementFormat.Xml))
            .Returns(new XmlStatementBuilder());

        _service =
            new StatementService(
                _repository.Object,
                _builderFactory.Object);
    }

    [Fact]
    public async Task Deve_gerar_xml_igual_ao_expected()
    {
        // Arrange

        ConfigureRepository();

        var request = CreateInvoice();

        var expectedXml =
            File.ReadAllText(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "Approval",
                    "expected.xml"));

        // Act

        var xml =
            await _service.GenerateXmlAsync(request);

        // Assert

        XDocument.Parse(xml)
            .ToString()
            .Should()
            .Be(
                XDocument
                    .Parse(expectedXml)
                    .ToString());
    }

    private InvoiceRequest CreateInvoice()
    {
        return new InvoiceRequest
        {
            Customer = "BigCo",

            Performances =
            [
                new PerformanceRequest
                {
                    PlayId="hamlet",
                    Audience=55
                },

                new PerformanceRequest
                {
                    PlayId="as-like",
                    Audience=35
                },

                new PerformanceRequest
                {
                    PlayId="othello",
                    Audience=40
                },

                new PerformanceRequest
                {
                    PlayId="henry-v",
                    Audience=20
                },

                new PerformanceRequest
                {
                    PlayId="romeo",
                    Audience=39
                },

                new PerformanceRequest
                {
                    PlayId="henry-v",
                    Audience=20
                }
            ]
        };
    }

    private void ConfigureRepository()
    {
        _repository.Setup(x => x.GetByIdAsync("hamlet"))
            .ReturnsAsync(
                new Play
                {
                    Id = "hamlet",
                    Name = "Hamlet",
                    Type = PlayType.Tragedy,
                    Lines = 3000
                });

        _repository.Setup(x => x.GetByIdAsync("as-like"))
            .ReturnsAsync(
                new Play
                {
                    Id = "as-like",
                    Name = "As You Like It",
                    Type = PlayType.Comedy,
                    Lines = 3200
                });

        _repository.Setup(x => x.GetByIdAsync("othello"))
            .ReturnsAsync(
                new Play
                {
                    Id = "othello",
                    Name = "Othello",
                    Type = PlayType.Tragedy,
                    Lines = 1600
                });

        _repository.Setup(x => x.GetByIdAsync("henry-v"))
            .ReturnsAsync(
                new Play
                {
                    Id = "henry-v",
                    Name = "Henry V",
                    Type = PlayType.Historical,
                    Lines = 3027
                });

        _repository.Setup(x => x.GetByIdAsync("romeo"))
            .ReturnsAsync(
                new Play
                {
                    Id = "romeo",
                    Name = "Romeo and Juliet",
                    Type = PlayType.Historical,
                    Lines = 3893
                });
    }
}