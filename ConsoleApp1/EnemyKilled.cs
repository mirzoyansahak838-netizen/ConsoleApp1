namespace ConsoleApp1;
public delegate void EnemyKilledHandler(object sender, EnemyKilled e);

public class EnemyKilled:EventArgs
{
    public Enemy enemy{ get; }
    public Tower tower{ get; }

    public EnemyKilled(Enemy enemy,  Tower tower)
    {
        this.enemy = enemy;
        this.tower = tower;
    }
}