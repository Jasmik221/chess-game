using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    internal class Pawn : Piece

    {
        

        public override Piece_Type Type => Piece_Type.Pawn;
        public override Player Color { get; }

        private readonly Direction forward;
        public Pawn(Player color)
        {
            Color = color;
            if(color == Player.White)
            {
                forward = Direction.North;
            }
            else
            {
                forward = Direction.South;
            }
        }
        public override Piece Copy()
        {
            Pawn copy = new Pawn(Color);
            copy.Has_Moved = Has_Moved;
                return copy;
        }
        private static bool CanMoveto(Position pos, Board board)
        {
            return Board.IsInside(pos) && board.isEmpty(pos);   
        }
        private bool CanAttack(Position pos, Board board)
        {
            if(!Board.IsInside(pos)|| board.isEmpty(pos))
            {
                return false;
            }
            return board[pos].Color != Color;

        }
        private IEnumerable<Move> ForwardMoves(Position from, Board board)
        {
            Position oneMovePos = from + forward;

            if (CanMoveto(oneMovePos, board))
            {
                yield return new NormalMove(from, oneMovePos);

                Position twoMovesPos = oneMovePos + forward;

                if (!Has_Moved && CanMoveto(twoMovesPos, board))
                {
                    yield return new NormalMove(from, twoMovesPos);
                }
            }
        }
        private IEnumerable<Move> DiagonalMoves(Position from, Board board)
        {
            foreach (Direction dir in new Direction[] { Direction.West, Direction.East })
            {
                Position to = from + forward + dir;

                if (CanAttack(to, board))
                {
                    yield return new NormalMove(from, to);
                }
            }
        }

        public override IEnumerable<Move> GetMoves(Position from, Board board)
        {
            return ForwardMoves(from, board).Concat(DiagonalMoves(from, board));
        }
        public override bool canCaptureKing(Position from, Board board)
        {
            return DiagonalMoves(from, board).Any(Move=>
            {
                Piece piece = board[Move.ToPos];
                return piece != null && piece.Type == Piece_Type.King;
            });
        }
    }
}
