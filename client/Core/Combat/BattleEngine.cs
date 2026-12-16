using CardStrategy.Client.Core.Models;

namespace CardStrategy.Client.Core.Combat;

/// <summary>
/// Deterministic battle rules live here. UI and VFX are observers only.
/// </summary>
public sealed class BattleEngine(DiceResolver dice)
{
    public BattleState CreateBattle(IEnumerable<CombatantState> allies, IEnumerable<CombatantState> enemies)
    {
        var state = new BattleState();
        state.Allies.AddRange(allies);
        state.Enemies.AddRange(enemies);
        if (state.Allies.Count == 0 || state.Enemies.Count == 0)
            throw new ArgumentException("A battle requires at least one ally and one enemy.");
        return state;
    }

    public ClashResult ResolveClash(BattleState state, CombatantState ally, CombatantState enemy,
        int ownMin, int ownMax, int enemyMin, int enemyMax)
    {
        EnsureActive(state);
        EnsureParticipant(state.Allies, ally);
        EnsureParticipant(state.Enemies, enemy);
        if (!ally.IsAlive || !enemy.IsAlive) throw new InvalidOperationException("Dead combatants cannot clash.");

        var result = dice.Clash(ownMin, ownMax, enemyMin, enemyMax);
        var target = result.Won ? enemy : ally;
        var damage = result.Won ? result.OwnRoll : result.EnemyRoll;
        var applied = target.TakeDamage(damage);
        state.Log.Add($"{(result.Won ? ally.Name : enemy.Name)} wins the clash ({result.OwnRoll} - {result.EnemyRoll}); {target.Name} takes {applied} damage.");

        if (state.IsVictory || state.IsDefeat) state.IsFinished = true;
        return result;
    }

    public void EndTurn(BattleState state)
    {
        EnsureActive(state);
        state.Turn++;
    }

    private static void EnsureActive(BattleState state)
    {
        if (state.IsFinished) throw new InvalidOperationException("Battle has already ended.");
    }

    private static void EnsureParticipant(IEnumerable<CombatantState> group, CombatantState target)
    {
        if (!group.Contains(target)) throw new ArgumentException("Combatant does not belong to this battle.");
    }
}
