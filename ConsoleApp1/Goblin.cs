namespace ConsoleApp1;

public class Goblin : Enemy
{
    private static int _count = 1;
    public override int BaseDamage { get; } = 1;
    public override int Reward { get; } = 3;
    public override int Speed { get; } = 2;

    public Goblin() : base("Goblin"+_count++)
    {
        Hp = 15;
        maxHp = 15;
    }
    public override int TakeDamage(int amount)
    {
        return base.TakeDamage(amount);
    }

    public override void OnTick()
    {
        base.OnTick();  
    }
}