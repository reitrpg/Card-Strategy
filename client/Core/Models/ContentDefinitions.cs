namespace CardStrategy.Client.Core.Models;

public sealed record CharacterDefinition(
    string Id, string Name, int MaxHp, int SpeedDiceMin, int SpeedDiceMax,
    IReadOnlyList<string> PassiveIds, IReadOnlyList<string> StartingCardIds);

public sealed record EnemyDefinition(
    string Id, string Name, int MaxHp, string StaggerResistance,
    IReadOnlyList<string> PassiveIds, IReadOnlyList<string> IntentCardIds);

public sealed record PassiveDefinition(string Id, string Name, string Description,
    string Trigger, string EffectId);

public sealed record StatusEffectDefinition(string Id, string Name, string Description,
    string Kind, string StackRule, int DefaultDuration);
