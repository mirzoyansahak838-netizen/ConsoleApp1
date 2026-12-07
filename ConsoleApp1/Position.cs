namespace ConsoleApp1;

public readonly struct Position
{
    public int Row { get; }
    public int Col { get; }
    public Position(int row, int col) { Row = row; Col = col; }
    // public int DistanceTo(Position other) { /* chess king distance */ }
    public override string ToString() => $"({Row},{Col})";
}