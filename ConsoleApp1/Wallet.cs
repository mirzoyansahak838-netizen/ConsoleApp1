namespace ConsoleApp1;

public class Wallet
{
    public int _gold
    {
        get;
        private set;
    }
    public  void Earn(int gold)
    {
        if (gold > 0)
        {
            _gold += gold;
        }
    }
    public void Spend(int gold)
    {
        if (gold > 0)
        {
            _gold -= gold;
        }
    }

    public  void OnEnemyKilled(object sender, EnemyKilled e)
    {
        Earn(e.enemy.Reward);
        Console.WriteLine($"+{e.enemy.Reward} gold (gold {_gold}).");
    }

}