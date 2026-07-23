using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Infrastructure.Builders;
using TheatricalPlayers.Infrastructure.Factories;

namespace TheatricalPlayers.Tests.Infrastructure.Factories;

public class StatementBuilderFactoryTests
{
    [Theory]
    [InlineData(StatementFormat.Text, typeof(TextStatementBuilder))]
    [InlineData(StatementFormat.Xml, typeof(XmlStatementBuilder))]
    public void Deve_retornar_builder_do_formato_solicitado(
        StatementFormat format,
        Type expectedType)
    {
        var factory = new StatementBuilderFactory(
        [
            new TextStatementBuilder(),
            new XmlStatementBuilder()
        ]);

        var builder = factory.Create(format);

        Assert.IsType(expectedType, builder);
    }
}