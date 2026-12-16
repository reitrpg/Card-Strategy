namespace CardStrategy.Client.Core.Effects;

public interface IGameEffect
{
    string Id { get; }
    void Apply(EffectContext context);
}

public sealed class EffectContext
{
    public required Action<string> WriteLog { get; init; }
    public required Action<string> RequestVfx { get; init; }
}

/// <summary>Only explicitly registered effects can execute. XML never contains executable code.</summary>
public sealed class EffectRegistry
{
    private readonly Dictionary<string, IGameEffect> _effects = new(StringComparer.Ordinal);

    public void Register(IGameEffect effect)
    {
        ArgumentNullException.ThrowIfNull(effect);
        if (!_effects.TryAdd(effect.Id, effect))
            throw new InvalidOperationException($"Effect already registered: {effect.Id}");
    }

    public bool TryApply(string id, EffectContext context)
    {
        if (!_effects.TryGetValue(id, out var effect)) return false;
        effect.Apply(context);
        return true;
    }

    public IReadOnlyCollection<string> RegisteredIds => _effects.Keys;
}
