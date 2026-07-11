using ConsoleChess.Game;
using ConsoleChess.Models.Enums;
using ConsoleChess.UI;

namespace ConsoleChess.Pieces;

internal class Pawn : Piece
{
    internal override bool IsValidMove(Square currentPosition, Square destination, Board board)
    {
        int direction = Color == Color.White ? 1 : -1;
        int rowDifference = destination.Row - currentPosition.Row;
        int columnDifference = destination.Column - currentPosition.Column;

        bool isDestinationEmpty = board.IsEmptySquare(destination);

        // Move one square forward
        if (columnDifference == 0 && rowDifference == direction && isDestinationEmpty)
        {
            return true;
        }

        // Move two square forward
        int startingRow = Color == Color.White ? 1 : 6;
        if (currentPosition.Row == startingRow && columnDifference == 0 && rowDifference == 2 * direction &&
            isDestinationEmpty)
        {
            Square middleSquare = new Square(currentPosition.Row + direction, currentPosition.Column);
            bool isMiddleEmpty = board.IsEmptySquare(middleSquare);

            if (isMiddleEmpty)
            {
                return true;
            }
        }

        return false;
    }
}