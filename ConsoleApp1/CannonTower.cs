namespace ConsoleApp1;

class CannonTower : Tower
{
    public CannonTower(Position position) : base(position) { }
    public override void Tick(Enemy[] enemies, Position[] path, Logger log)
    {
        int i = 0;
        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsAlive)
            {
                if (DistanceTo(path[enemy.PathIndex]) <= 3)
                {
                    log($"Cannon({Position.Row},{Position.Col}) hits {enemy.Name} for { enemy.TakeDamage(10)} ({enemy.Hp}/{enemy.maxHp}) at index ({path[enemy.PathIndex].Row},{path[enemy.PathIndex].Col})");
                    targetEnemyIndex = i;
                    break;
                }
            }

            i++;
        }

        int j = 0;

        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsAlive)
            {
                if (DistanceTo(path[enemy.PathIndex]) <= 1)
                {
                    log($"Cannon({Position.Row},{Position.Col}) splash {enemy.Name} for { enemy.TakeDamage(4)} ({enemy.Hp}/{enemy.maxHp}) at index ({path[enemy.PathIndex].Row},{path[enemy.PathIndex].Col})");
                    targetEnemyIndex = j;
                }
            }
            j++;
        }

    }
}