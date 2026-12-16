using System.Xml;
using System.Xml.Linq;
using CardStrategy.Client.Core.Models;

namespace CardStrategy.Client.Data;

public sealed class CardXmlLoader
{
    private static readonly XmlReaderSettings SafeSettings = new()
    {
        DtdProcessing = DtdProcessing.Prohibit,
        XmlResolver = null,
        IgnoreComments = true
    };

    public IReadOnlyList<CardDefinition> Load(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var reader = XmlReader.Create(stream, SafeSettings);
        var root = XDocument.Load(reader).Root;
        if (root?.Name != "Cards") throw new InvalidDataException("Expected a Cards root element.");
        if ((string?)root.Attribute("schemaVersion") != "1")
            throw new InvalidDataException("Unsupported card data schema version.");

        return root.Elements("Card").Select(ParseCard).ToArray();
    }

    private static CardDefinition ParseCard(XElement element)
    {
        var id = Required(element, "id");
        var name = Required(element, "name");
        if (!int.TryParse((string?)element.Attribute("cost"), out var cost) || cost < 0)
            throw new InvalidDataException($"Card '{id}' has an invalid cost.");

        var dice = element.Element("Dice")?.Elements("Die").Select(d =>
        {
            var type = Required(d, "type");
            if (!int.TryParse((string?)d.Attribute("min"), out var min) ||
                !int.TryParse((string?)d.Attribute("max"), out var max))
                throw new InvalidDataException($"Card '{id}' has an invalid die.");
            return new DieDefinition(type, min, max).Validate();
        }).ToArray() ?? [];

        var effects = element.Element("Effects")?.Elements("Effect").Select(e =>
            new EffectDefinition(Required(e, "id"), (string?)e.Attribute("trigger") ?? "OnUse",
                (string?)e.Attribute("vfx"))).ToArray() ?? [];

        return new CardDefinition(id, name, cost, element.Element("Description")?.Value ?? "", dice, effects);
    }

    private static string Required(XElement element, string attribute)
    {
        var value = (string?)element.Attribute(attribute);
        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidDataException($"Missing required attribute '{attribute}'.")
            : value;
    }
}
