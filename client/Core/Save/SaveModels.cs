namespace CardStrategy.Client.Core.Save;

public sealed record SaveEnvelope(int SchemaVersion, DateTimeOffset SavedAt, PlayerSave Data);

public sealed record PlayerSave(
    int Record,
    int CurrentAct,
    string? SelectedCharacterId,
    IReadOnlyList<string> UnlockedCharacters,
    IReadOnlyList<string> PermanentUpgrades);

public static class SaveSerializer
{
    public const int CurrentSchemaVersion = 1;
    private static readonly System.Text.Json.JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static string Serialize(PlayerSave save) =>
        System.Text.Json.JsonSerializer.Serialize(
            new SaveEnvelope(CurrentSchemaVersion, DateTimeOffset.UtcNow, save), Options);

    public static SaveEnvelope Deserialize(string json)
    {
        var envelope = System.Text.Json.JsonSerializer.Deserialize<SaveEnvelope>(json, Options)
            ?? throw new InvalidDataException("Save data is empty.");
        if (envelope.SchemaVersion != CurrentSchemaVersion)
            throw new InvalidDataException($"Unsupported save schema: {envelope.SchemaVersion}");
        return envelope;
    }
}
