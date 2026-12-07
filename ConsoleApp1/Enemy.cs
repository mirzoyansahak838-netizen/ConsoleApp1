using System.Reflection.Metadata;

namespace ConsoleApp1;

public abstract class Enemy
{
    public string Name { get; } // "Orc#1"
    public int Hp { get; protected set; }
    public  int maxHp;
    public int PathIndex { get; set; } = -1; // which cell of the path the enemy is on
    public bool IsAlive => Hp > 0;
    public abstract int Speed { get; }
    public abstract int Reward { get; }
    public abstract int BaseDamage { get; }
    protected int target { get; } =  ClassForMethods.FindPath(Game.map).Length-1;

    public void TakeDamage()
    {
        Hp = 0;
    }

    protected Enemy(string name)
    {
        Name = name;
        
    }

    public virtual int TakeDamage(int amount)
    { 
        Hp = (Hp - amount > 0) ? Hp - amount : 0;
       return  amount;
    }

    public virtual void OnTick()
    {
        if(PathIndex + Speed <= target && PathIndex != -1 )
        {
            PathIndex += Speed;
        }
        else if (PathIndex + Speed > target && PathIndex != -1  )
        {
            PathIndex = target;
        }
        else if (PathIndex == -1 )
        {
            PathIndex = 0;

        }
    
       
    } // Troll uses this to get Hp back


}