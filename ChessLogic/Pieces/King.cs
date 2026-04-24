using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    internal class King : Piece

    {
        public override Piece_Type Type => Piece_Type.King;
        public override Player Color { get; }

        private static readonly Direction[] dirs = new Direction[]
        {
             Direction.North,
    Direction.South,
    Direction.East,
    Direction.West,
    Direction.NorthWest,
    Direction.NorthEast,
    Direction.SouthWest,
    Direction.SouthEast
        };
        public King(Player color)
        {
            Color = color;
        }

        public override Piece Copy()
        {
            King copy = new King(Color);
            copy.Has_Moved = Has_Moved;
            return copy;
        }
        private IEnumerable<Position> MovePositions(Position from, Board board)
        {
            foreach (Direction dir in dirs)
            {
                Position to = from + dir;

                if (!Board.IsInside(to))
                {
                    continue;
                }

                if (board.isEmpty(to) || board[to].Color != Color)
                {
                    yield return to;
                }
            }
        }
        public override IEnumerable<Move> GetMoves(Position from, Board board)
        {
            foreach (Position to in MovePositions(from, board))
            {
                yield return new NormalMove(from, to);
            }
        }
        public override bool canCaptureKing(Position from, Board board)
        {
            return MovePositions(from, board).Any(pos =>
            {
                Piece piece = board[pos];
                return piece != null && piece.Type == Piece_Type.King;
            });
        }
    }
}
