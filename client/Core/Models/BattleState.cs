namespace CardStrategy.Client.Core.Models;

public sealed class BattleState
{
    public int Turn { get; internal set; } = 1;
    public bool IsFinished { get; internal set; }
    public List<CombatantState> Allies { get; } = [];
    public List<CombatantState> Enemies { get; } = [];
    public List<string> Log { get; } = [];

    public bool IsVictory => Enemies.All(x => !x.IsAlive);
    public bool IsDefeat => Allies.All(x => !x.IsAlive);
}

public sealed class CombatantState(string id, string name, int maxHp)
{
    public string Id { get; } = id;
    public string Name { get; } = name;
    public int MaxHp { get; } = Math.Max(1, maxHp);
    public int Hp { get; private set; } = Math.Max(1, maxHp);
    public bool IsAlive => Hp > 0;

    public int TakeDamage(int amount)
    {
        var applied = Math.Clamp(amount, 0, Hp);
        Hp -= applied;
        return applied;
    }

    public void Heal(int amount) => Hp = Math.Min(MaxHp, Hp + Math.Max(0, amount));
}
