using System.Xml.Linq;
using TheatricalPlayers.Application.Interfaces;

namespace TheatricalPlayers.Infrastructure.Builders;

/// <summary>
/// Responsável pela geração do XML.
/// </summary>
public class XmlStatementBuilder : IStatementBuilder
{
    private XElement? _statement;

    public void Start(string customer)
    {
        _statement = new XElement("statement",
            new XAttribute("customer", customer));
    }

    public void AddPerformance(
        string playName,
        decimal amount,
        int audience)
    {
        _statement!.Add(
            new XElement("performance",
                new XElement("play", playName),
                new XElement("audience", audience),
                new XElement("amount", amount)));
    }

    public void Finish(
        decimal total,
        int credits)
    {
        _statement!.Add(
            new XElement("total", total));

        _statement.Add(
            new XElement("credits", credits));
    }

    public string Build()
    {
        return new XDocument(_statement!).ToString();
    }
}