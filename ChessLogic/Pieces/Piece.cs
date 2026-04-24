using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ChessLogic
{
    public abstract class Piece
    {
        public abstract Piece_Type Type { get; }
        public abstract Player Color { get; }
        public bool Has_Moved { get; set; } = false;
        public abstract Piece Copy();

        public abstract IEnumerable<Move> GetMoves(Position from, Board board);// This method is used to check if a piece can capture the opponent's king,
                                                                               // which is important for determining check and checkmate conditions.
        protected IEnumerable<Position> MovePositionsInDir(Position from, Board board, Direction dir)// This method is used to calculate the possible move positions
                                                                                                     // for pieces that can move in straight lines (like Rooks, Bishops, and Queens).
        {
            for (Position pos = from + dir; Board.IsInside(pos); pos += dir)
            {
                if (board.isEmpty(pos))
                {
                    yield return pos;
                    continue;
                }

                Piece piece = board[pos];

                if (piece.Color != Color)
                {
                    yield return pos;
                }

                yield break;
            }
        }
        protected IEnumerable<Position> MovePositionsInDir(Position from, Board board, Direction[] dirs)// This method is used to calculate the possible move positions
                                                                                                        // for pieces that can move in multiple directions (like Queens).
        {
            return dirs.SelectMany(dir => MovePositionsInDir(from, board, dirs));
        }
        public virtual bool canCaptureKing(Position from, Board board)
        {

            return GetMoves(from, board).Any(move =>
            {
                Piece piece = board[move.ToPos];
                return piece != null && piece.Type == Piece_Type.King;
            });
        } 
    }
}
