namespace ConsoleApp1;
public delegate void BaseDamageHandler(object sender, BaseDamage e);
public class BaseDamage : EventArgs
{
    public Enemy enemy  { get;}
    public Game game { get; }

    public BaseDamage(Enemy enemy, Game game)
    {
        this.enemy = enemy;
        this.game = game;
    }
}