using System.Data;
using System.Security.Cryptography;

namespace ConsoleApp1;

public class Game
{
    public int  BaseHp { get; private set; } = 10;
    public readonly int maxHp;
    private event EnemySpawnedHandler Enemy_Spawned;
    private event EnemyKilledHandler Enemy_Killed;
    private event BaseDamageHandler BaseDamage;
    public Wallet w = new  Wallet();
    public Game()
    {
        maxHp = BaseHp;
    }
    public void TakeDamage(int damage)
    { 
        BaseHp -= damage;
    }
    public static char[,] map =
    {
        { 'S', '#', '#', '.', '.', '.' },
        { '.', '.', '#', '.', 'A', '.' },
        { '.', 'C', '#', '#', '#', '.' },
        { '.', '.', '.', '.', '#', 'B' },
    };
    Enemy[][] waves =
    {
        new Enemy[] { new Orc(), new Goblin(), new Orc() },
        new Enemy[]{ new Goblin(),new Goblin(),new Goblin(),new Goblin(),new Goblin() },
        new Enemy[] { new Troll(), new Orc() }
    };

    private Tower[] towers =
    {
        new ArrowTower(new Position(1, 4)),
        new CannonTower(new Position(2, 1))
    };


    public void Fight()
    {
        Position[] path = ClassForMethods.FindPath(map);
        int count = 0;

        while (count < waves.Length && BaseHp > 0)
        {
            Enemy[] currentWave = waves[count];

            foreach (Enemy enemy in currentWave)
            {
                if (!enemy.IsAlive)
                    continue;

                enemy.OnTick();

                if (enemy.PathIndex == 0)
                {
                    Enemy_Spawned += ConsoleLogger.OnEnemySpawned;
                    Enemy_Spawned?.Invoke(this, new EnemySpawned(enemy));
                    Enemy_Spawned -= ConsoleLogger.OnEnemySpawned;
                }

                if (enemy.PathIndex == path.Length - 1)
                {
                    BaseDamage += ConsoleLogger.OnBaseDamage;
                    BaseDamage?.Invoke(this, new BaseDamage(enemy, this));
                    BaseDamage -= ConsoleLogger.OnBaseDamage;

                    enemy.TakeDamage();
                }
            }

            if (BaseHp <= 0)
                break;
            foreach (Tower tower in towers)
            {
                bool[] wasAlive = currentWave
                    .Select(enemy => enemy.IsAlive)
                    .ToArray();

                tower.Tick(currentWave, path, Console.WriteLine);
                for (int i = 0; i < currentWave.Length; i++)
                {
                    if (wasAlive[i] && !currentWave[i].IsAlive)
                    {
                        Enemy_Killed += ConsoleLogger.OnEnemyKilled;
                        Enemy_Killed?.Invoke(
                            this,
                            new EnemyKilled(currentWave[i], tower));
                        Enemy_Killed -= ConsoleLogger.OnEnemyKilled;

                        Enemy_Killed += w.OnEnemyKilled;
                        Enemy_Killed?.Invoke(
                            this,
                            new EnemyKilled(currentWave[i], tower));
                        Enemy_Killed -= w.OnEnemyKilled;
                    }
                }
            }

            bool allDead = currentWave.All(enemy => !enemy.IsAlive);

            if (allDead)
            {
                Console.WriteLine($"Wave {count + 1} cleared!");
                count++;
            }
        }

        if (BaseHp <= 0)
            Console.WriteLine("GAME OVER!");
        else
            Console.WriteLine("YOU WIN!");
    }

}