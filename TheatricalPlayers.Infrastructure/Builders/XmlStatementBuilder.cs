using System.Globalization;
using System.Xml.Linq;
using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Application.Interfaces;

namespace TheatricalPlayers.Infrastructure.Builders;

public class XmlStatementBuilder : IStatementBuilder
{
    private XElement _root = null!;
    private XElement _items = null!;
    public StatementFormat SupportedFormat => StatementFormat.Xml;

    public void Start(string customer)
    {
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";
        XNamespace xsd = "http://www.w3.org/2001/XMLSchema";

        _root = new XElement("Statement",
            new XAttribute(XNamespace.Xmlns + "xsi", xsi),
            new XAttribute(XNamespace.Xmlns + "xsd", xsd),
            new XElement("Customer", customer));

        _items = new XElement("Items");

        _root.Add(_items);
    }

    public void AddPerformance(
        string playName,
        decimal amount,
        int credits,
        int audience)
    {
        _items.Add(
            new XElement("Item",

                //new XElement(
                //    "PlayName", 
                //    playName),

                new XElement(
                    "AmountOwed",
                    amount.ToString(
                        CultureInfo.InvariantCulture)),

                new XElement(
                    "EarnedCredits",
                    credits),

                new XElement(
                    "Seats",
                    audience)
            ));
    }

    public void Finish(
        decimal total,
        int credits)
    {
        _root.Add(
            new XElement(
                "AmountOwed",
                total.ToString(
                    CultureInfo.InvariantCulture)));

        _root.Add(
            new XElement(
                "EarnedCredits",
                credits));
    }

    public string Build()
    {
        return new XDocument(

            new XDeclaration(
                "1.0",
                "utf-8",
                null),

            _root

        ).ToString();
    }
}