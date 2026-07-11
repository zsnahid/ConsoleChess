using ConsoleChess.Game;
using ConsoleChess.Models.Enums;
using ConsoleChess.UI;

namespace ConsoleChess.Pieces;


internal abstract class Piece
{
    internal Color Color { get; set; }
    internal abstract bool IsValidMove(Square currentPosition, Square destination, Board board);
}