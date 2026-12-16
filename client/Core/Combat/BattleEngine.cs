using CardStrategy.Client.Core.Models;

namespace CardStrategy.Client.Core.Combat;

/// <summary>
/// Deterministic battle rules live here. UI and VFX are observers only.
/// A clash decides whether dice continue; it does not itself deal HP damage.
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
        var outcome = result.Tied ? "ties" : result.Won ? "wins" : "loses";
        state.Log.Add($"{ally.Name} {outcome} the clash ({result.OwnRoll} - {result.EnemyRoll}).");
        return result;
    }

    public int ResolveHit(BattleState state, CombatantState attacker, CombatantState target, int damage)
    {
        EnsureActive(state);
        EnsureParticipant(state.Allies.Concat(state.Enemies), attacker);
        EnsureParticipant(state.Allies.Concat(state.Enemies), target);
        if (!attacker.IsAlive || !target.IsAlive) throw new InvalidOperationException("Dead combatants cannot act.");
        if (ReferenceEquals(attacker, target)) throw new ArgumentException("A combatant cannot target itself.");

        var applied = target.TakeDamage(damage);
        state.Log.Add($"{attacker.Name} hits {target.Name} for {applied} damage.");
        if (state.IsVictory || state.IsDefeat) state.IsFinished = true;
        return applied;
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
