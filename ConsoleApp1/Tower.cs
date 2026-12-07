namespace ConsoleApp1;


public abstract class Tower
{
    public  int targetEnemyIndex;

    public int DistanceTo(Position other)
    {
        return Math.Max(
            Math.Abs(Position.Row - other.Row),
            Math.Abs(Position.Col - other.Col)
        );
    }
    public Position Position { get; }
    public TargetPicker Targeting { get; set; }

    public Tower(Position position)
    {
        Position = position;
    }

    public abstract void Tick(Enemy[] enemies, Position[] path, Logger log);
}
