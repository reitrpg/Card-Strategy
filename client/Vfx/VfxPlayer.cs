namespace CardStrategy.Client.Vfx;

/// <summary>
/// VFX playback is presentation-only. It must never decide or delay battle results.
/// </summary>
public sealed class VfxPlayer
{
    public event Action<string>? Requested;

    public Task PlayAsync(string effectId)
    {
        if (string.IsNullOrWhiteSpace(effectId))
            return Task.CompletedTask;

        Requested?.Invoke(effectId);
        return Task.CompletedTask;
    }
}
