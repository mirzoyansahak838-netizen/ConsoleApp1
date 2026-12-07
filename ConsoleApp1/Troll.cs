namespace ConsoleApp1;

public class Troll : Enemy
{
    private static int _count = 1;
    public override int BaseDamage { get; } = 3;
    public override int Reward { get; } = 20;
    public override int Speed { get; } = 1;
    public Troll() : base("Troll"+_count++)
    {
        Hp = 80;
        maxHp = 80;
    }
    public override int TakeDamage(int amount)
    {
        return base.TakeDamage(amount-2);
    }
    

    public override void OnTick()
    {
        base.OnTick();
        Hp += 3;
    }
}