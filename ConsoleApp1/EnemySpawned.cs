namespace ConsoleApp1;
public delegate void EnemySpawnedHandler(object sender, EnemySpawned e);
public class EnemySpawned : EventArgs
{
    public Enemy enemy { get; }

    public EnemySpawned(Enemy enemy)
    {
        this.enemy = enemy;
    }
}