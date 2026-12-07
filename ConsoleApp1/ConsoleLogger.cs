namespace ConsoleApp1;

public class ConsoleLogger
{
    public static void OnEnemySpawned(object sender, EnemySpawned e)
    {
        Console.WriteLine($"{e.enemy.Name} spawned at (0,0)");
    }

    public static void OnEnemyKilled(object sender, EnemyKilled e)
    {
        Console.WriteLine($"{e.enemy.Name} was killed by {e.tower.GetType().Name}");  //optagorcumenq enq GetType qani vor Tower cnox dasy chuni Name property
    }

    public static void OnBaseDamage(object sender, BaseDamage e)
    {
        e.game.TakeDamage(e.enemy.BaseDamage);
        Console.WriteLine($"{e.enemy.Name} reached the base! Base ({e.game.BaseHp}/{e.game.maxHp})");
    }
}