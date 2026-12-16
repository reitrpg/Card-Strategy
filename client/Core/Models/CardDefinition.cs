namespace CardStrategy.Client.Core.Models;

public sealed record CardDefinition(
    string Id,
    string Name,
    int Cost,
    string Description,
    IReadOnlyList<DieDefinition> Dice,
    IReadOnlyList<EffectDefinition> Effects);

public sealed record DieDefinition(string Type, int Min, int Max)
{
    public DieDefinition Validate()
    {
        if (Min < 0 || Max < Min) throw new ArgumentOutOfRangeException(nameof(Min), "Invalid die range.");
        return this;
    }
}

public sealed record EffectDefinition(string Id, string Trigger, string? VfxId = null);
