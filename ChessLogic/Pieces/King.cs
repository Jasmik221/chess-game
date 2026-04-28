using ChessLogic;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ChessLogic
{
    internal class King : Piece
    {
        public override Piece_Type Type => Piece_Type.King;
        public override Player Color { get; }

        // all 8 directions king can move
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

        // check if there is a rook in given position that hasn't moved yet
        private static bool IsRookmove(Position pos, Board board)
        {
            if (board.isEmpty(pos))
            {
                return false;
            }

            Piece piece = board[pos];
            return piece.Type == Piece_Type.Rook && !piece.Has_Moved;
        }

        // check if all squares between king and rook are empty
        private static bool AllEpmty(IEnumerable<Position> positions, Board board)
        {
            return positions.All(pos => board.isEmpty(pos));
        }

        // king side castling (short castle)
        private bool CanCastleKs(Position from, Board board)
        {
            if (Has_Moved)
            {
                return false;
            }

            Position rookPos = new Position(from.Row, 7);

            Position[] betweenPositions = new Position[]
            {
                new Position(from.Row, 5),
                new Position(from.Row, 6)
            };

            return IsRookmove(rookPos, board) && AllEpmty(betweenPositions, board);
        }

        // queen side castling (long castle)
        private bool CanCastleQs(Position from, Board board)
        {
            if (Has_Moved)
            {
                return false;
            }

            Position rookPos = new Position(from.Row, 0);

            Position[] betweenPositions = new Position[]
            {
                new Position(from.Row, 1),
                new Position(from.Row, 2),
                new Position(from.Row, 3)
            };

            return IsRookmove(rookPos, board) && AllEpmty(betweenPositions, board);
        }

        public override Piece Copy()
        {
            King copy = new King(Color);
            copy.Has_Moved = Has_Moved;
            return copy;
        }

        // normal king moves (1 square in any direction)
        private IEnumerable<Position> MovePositions(Position from, Board board)
        {
            foreach (Direction dir in dirs)
            {
                Position to = from + dir;

                if (!Board.IsInside(to))
                {
                    continue;
                }

                // allow move if square is empty or enemy piece
                if (board.isEmpty(to) || board[to].Color != Color)
                {
                    yield return to;
                }
            }
        }

        public override IEnumerable<Move> GetMoves(Position from, Board board)
        {
            // standard king moves
            foreach (Position to in MovePositions(from, board))
            {
                yield return new NormalMove(from, to);
            }

            // castling moves (if allowed)
            if (CanCastleKs(from, board))
            {
                yield return new Castle(MoveType.CastleKS, from);
            }

            if (CanCastleQs(from, board))
            {
                yield return new Castle(MoveType.CastleQS, from);
            }
        }

        public override bool canCaptureKing(Position from, Board board)
        {
            // used for check detection (ignore legality, just raw attack)
            return MovePositions(from, board).Any(pos =>
            {
                Piece piece = board[pos];
                return piece != null && piece.Type == Piece_Type.King;
            });
        }
    }
}