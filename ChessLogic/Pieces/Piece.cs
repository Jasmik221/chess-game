using ChessLogic;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ChessLogic
{
    public abstract class Piece
    {
        public abstract Piece_Type Type { get; }
        public abstract Player Color { get; }

        // used for special moves like castling and double pawn move
        public bool Has_Moved { get; set; } = false;

        public abstract Piece Copy();

        // returns all raw moves for this piece
        public abstract IEnumerable<Move> GetMoves(Position from, Board board);

        // moves in one direction until blocked
        protected IEnumerable<Position> MovePositionsInDir(Position from, Board board, Direction dir)
        {
            for (Position pos = from + dir; Board.IsInside(pos); pos += dir)
            {
                if (board.isEmpty(pos))
                {
                    yield return pos;
                    continue;
                }

                Piece piece = board[pos];

                // enemy piece can be captured, then stop
                if (piece.Color != Color)
                {
                    yield return pos;
                }

                yield break;
            }
        }

        // combines moves from multiple directions
        protected IEnumerable<Position> MovePositionsInDir(Position from, Board board, Direction[] dirs)
        {
            return dirs.SelectMany(dir => MovePositionsInDir(from, board, dir));
        }

        public virtual bool canCaptureKing(Position from, Board board)
        {
            // used for check detection
            return GetMoves(from, board).Any(move =>
            {
                Piece piece = board[move.ToPos];
                return piece != null && piece.Type == Piece_Type.King;
            });
        }
    }
}