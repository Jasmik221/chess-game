using System.Numerics;

namespace ChessLogic
{
    public class Position
    {
        public int Row { get; }
        public int Column { get; }

        public Position(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public Player SquareColor()
        {
            return (Row + Column) % 2 == 0 ? Player.White : Player.Black;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Position other)
            {
                return Row == other.Row && Column == other.Column;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Column);
        }

        public static bool operator ==(Position? left, Position? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(Position? left, Position? right)
        {
            return !(left == right);
        }
        // Define addition operator to move a position in a given direction
        public static Position operator +(Position position, Direction direction)
        {
            return new Position(position.Row + direction.RowDelta, position.Column + direction.ColumnDelta);
        }
    }
}
