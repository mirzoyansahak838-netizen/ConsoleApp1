namespace ConsoleApp1;

class ArrowTower : Tower
{


    public ArrowTower(Position position) : base(position) { }
    public override void Tick(Enemy[] enemies, Position[] path, Logger log)
    {
        int i = 0;
        foreach (Enemy enemy in enemies)
        {
            
            if (enemy.IsAlive )
            {
                if (DistanceTo(path[enemy.PathIndex]) <= 1)
                {
                    log($"Arrow({Position.Row},{Position.Col}) hits {enemy.Name} for { enemy.TakeDamage(6)} ({enemy.Hp}/{enemy.maxHp}) at index ({path[enemy.PathIndex].Row},{path[enemy.PathIndex].Col})");
                    targetEnemyIndex = i;
                    break;
                }
            }

            i++;
        }
    }
}