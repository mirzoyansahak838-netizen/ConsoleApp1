namespace ConsoleApp1;

public class Orc : Enemy
{
    public override int Speed => 1;
    public override int Reward  { get; } = 5;
    public override int BaseDamage => 1;
    
    private static int _count = 1;

    public Orc() : base("Orc" + _count++)
    {
        Hp = 30;
        maxHp = 30;
    }
    public override void OnTick()
    {
        base.OnTick();
    }
    
    public override int TakeDamage(int amount)
    {
        return base.TakeDamage(amount);
    }
}