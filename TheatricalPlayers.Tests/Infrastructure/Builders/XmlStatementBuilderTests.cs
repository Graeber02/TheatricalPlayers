using System.Xml.Linq;
using TheatricalPlayers.Infrastructure.Builders;
using Xunit;

namespace TheatricalPlayers.Tests.Infrastructure.Builders;

public class XmlStatementBuilderTests
{
    [Fact]
    public void Deve_gerar_xml_igual_ao_xml_esperado()
    {
        // Arrange

        var builder = new XmlStatementBuilder();

        builder.Start("BigCo");

        builder.AddPerformance("NomeDaPeca1", 650m, 25, 55);
        builder.AddPerformance("NomeDaPeca2", 547m, 12, 35);
        builder.AddPerformance("NomeDaPeca3", 456m, 10, 40);
        builder.AddPerformance("NomeDaPeca4", 705.4m, 0, 20);
        builder.AddPerformance("NomeDaPeca5", 931.6m, 9, 39);
        builder.AddPerformance("NomeDaPeca6", 705.4m, 0, 20);

        builder.Finish(3995.4m, 56);

        var generatedXml = builder.Build();

        var expectedXml =
            File.ReadAllText(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "Approval",
                    "expected.xml"));

        // Act

        var expected =
            XDocument.Parse(expectedXml);

        var actual =
            XDocument.Parse(generatedXml);

        // Assert

        Assert.True(
            XNode.DeepEquals(expected, actual));
    }
}