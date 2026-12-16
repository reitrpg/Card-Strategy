namespace CardStrategy.Client.Core.Combat;

public sealed class DiceResolver(Random? random = null)
{
    private readonly Random _random = random ?? Random.Shared;

    public int Roll(int min, int max)
    {
        if (min < 0 || max < min) throw new ArgumentOutOfRangeException(nameof(min));
        return _random.Next(min, checked(max + 1));
    }

    public ClashResult Clash(int ownMin, int ownMax, int enemyMin, int enemyMax)
    {
        var own = Roll(ownMin, ownMax);
        var enemy = Roll(enemyMin, enemyMax);
        return new ClashResult(own, enemy, own.CompareTo(enemy));
    }

    public static double WinRate(int ownMin, int ownMax, int enemyMin, int enemyMax)
    {
        if (ownMin < 0 || enemyMin < 0 || ownMax < ownMin || enemyMax < enemyMin)
            throw new ArgumentOutOfRangeException(nameof(ownMin));
        var wins = 0;
        var total = 0;
        for (var own = ownMin; own <= ownMax; own++)
        for (var enemy = enemyMin; enemy <= enemyMax; enemy++)
        {
            total++;
            if (own > enemy) wins++;
        }
        return total == 0 ? 0 : (double)wins / total;
    }
}

public sealed record ClashResult(int OwnRoll, int EnemyRoll, int Comparison)
{
    public bool Won => Comparison > 0;
    public bool Lost => Comparison < 0;
    public bool Tied => Comparison == 0;
}
