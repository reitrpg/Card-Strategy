using System.Xml;
using System.Xml.Linq;
using CardStrategy.Client.Core.Models;

namespace CardStrategy.Client.Data;

/// <summary>Loads trusted-format data definitions. XML is never treated as executable code.</summary>
public sealed class ContentCatalog
{
    public IReadOnlyDictionary<string, CharacterDefinition> Characters { get; private set; }
        = new Dictionary<string, CharacterDefinition>();
    public IReadOnlyDictionary<string, EnemyDefinition> Enemies { get; private set; }
        = new Dictionary<string, EnemyDefinition>();
    public IReadOnlyDictionary<string, PassiveDefinition> Passives { get; private set; }
        = new Dictionary<string, PassiveDefinition>();
    public IReadOnlyDictionary<string, StatusEffectDefinition> StatusEffects { get; private set; }
        = new Dictionary<string, StatusEffectDefinition>();
    public IReadOnlyDictionary<string, CardDefinition> Cards { get; private set; }
        = new Dictionary<string, CardDefinition>();

    public void LoadCharacters(Stream stream) => Characters = ReadItems(stream, "Characters", "Character",
        x => new CharacterDefinition(Required(x, "id"), Required(x, "name"), PositiveInt(x, "maxHp"),
            PositiveInt(x, "speedDiceMin"), PositiveInt(x, "speedDiceMax"),
            ReadIds(x, "Passives"), ReadIds(x, "StartingCards")));

    public void LoadEnemies(Stream stream) => Enemies = ReadItems(stream, "Enemies", "Enemy",
        x => new EnemyDefinition(Required(x, "id"), Required(x, "name"), PositiveInt(x, "maxHp"),
            (string?)x.Attribute("staggerResistance") ?? "Normal",
            ReadIds(x, "Passives"), ReadIds(x, "IntentCards")));

    public void LoadPassives(Stream stream) => Passives = ReadItems(stream, "Passives", "Passive",
        x => new PassiveDefinition(Required(x, "id"), Required(x, "name"),
            (string?)x.Element("Description") ?? "", Required(x, "trigger"), Required(x, "effectId")));

    public void LoadStatusEffects(Stream stream) => StatusEffects = ReadItems(stream, "StatusEffects", "StatusEffect",
        x => new StatusEffectDefinition(Required(x, "id"), Required(x, "name"),
            (string?)x.Element("Description") ?? "", Required(x, "kind"),
            (string?)x.Attribute("stackRule") ?? "Add", NonNegativeInt(x, "duration")));

    private static IReadOnlyDictionary<string, T> ReadItems<T>(Stream stream, string rootName,
        string itemName, Func<XElement, T> parser) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(stream);
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var reader = XmlReader.Create(stream, settings);
        var root = XDocument.Load(reader).Root;
        if (root?.Name != rootName || (string?)root.Attribute("schemaVersion") != "1")
            throw new InvalidDataException($"Invalid {rootName} document or schema version.");
        var items = root.Elements(itemName).Select(parser).ToArray();
        var result = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (var item in items)
        {
            var id = item switch
            {
                CharacterDefinition x => x.Id,
                EnemyDefinition x => x.Id,
                PassiveDefinition x => x.Id,
                StatusEffectDefinition x => x.Id,
                CardDefinition x => x.Id,
                _ => throw new InvalidDataException("Unsupported content type.")
            };
            if (!result.TryAdd(id, item)) throw new InvalidDataException($"Duplicate content id: {id}");
        }
        return result;
    }

    private static string Required(XElement x, string name) =>
        string.IsNullOrWhiteSpace((string?)x.Attribute(name))
            ? throw new InvalidDataException($"Missing '{name}' attribute.")
            : (string)x.Attribute(name)!;

    private static int PositiveInt(XElement x, string name) =>
        int.TryParse((string?)x.Attribute(name), out var value) && value > 0
            ? value : throw new InvalidDataException($"'{name}' must be a positive integer.");

    private static int NonNegativeInt(XElement x, string name) =>
        int.TryParse((string?)x.Attribute(name), out var value) && value >= 0
            ? value : throw new InvalidDataException($"'{name}' must be a non-negative integer.");

    private static IReadOnlyList<string> ReadIds(XElement x, string container) =>
        x.Element(container)?.Elements("Id").Select(e => e.Value.Trim())
            .Where(v => v.Length > 0).ToArray() ?? [];
}
