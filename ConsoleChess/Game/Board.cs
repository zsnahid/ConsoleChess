using ConsoleChess.Pieces;
using ConsoleChess.UI;

namespace ConsoleChess.Game;

// The Board class represents the state of the chessboard, no the game logic
public class Board
{
    private readonly Piece?[,] _grid = new Piece?[8, 8];

    // internal Piece? GetPiece(Square square)
    // {
    //     if (square.Row < 0 || square.Row > 7 || square.Column < 0 || square.Column > 7)
    //     {
    //         return null;
    //     }
    //     return _grid[square.Row, square.Column];
    // }

    internal bool IsEmptySquare(Square square)
    {
        if (square.Row < 0 || square.Row > 7 || square.Column < 0 || square.Column > 7)
        {
            return false;
        }

        return _grid[square.Row, square.Column] == null;
    }
}