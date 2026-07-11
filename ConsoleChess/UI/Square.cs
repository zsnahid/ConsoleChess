namespace ConsoleChess.UI;

internal class Square
{
    internal int Row { get; set; }
    internal int Column { get; set; }

    internal Square(int row, int column)
    {
        Row = row;
        Column = column;
    }
}