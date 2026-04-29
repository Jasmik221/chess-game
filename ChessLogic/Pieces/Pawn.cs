using System;
using System.Collections.Generic;
using System.Linq;

namespace ChessLogic
{
    internal class Pawn : Piece
    {
        // Type of this piece
        public override Piece_Type Type => Piece_Type.Pawn;

        // Color of the pawn (White / Black)
        public override Player Color { get; }

        // Direction in which the pawn moves
        private readonly Direction forward;

        public Pawn(Player color)
        {
            Color = color;

            // Set movement direction based on color
            if (color == Player.White)
            {
                forward = Direction.North;
            }
            else
            {
                forward = Direction.South;
            }
        }

        // Creates a copy of the pawn (used for board simulation)
        public override Piece Copy()
        {
            Pawn copy = new Pawn(Color);
            copy.Has_Moved = Has_Moved;
            return copy;
        }

        // Checks if pawn can move forward to empty square
        private static bool CanMoveTo(Position pos, Board board)
        {
            return Board.IsInside(pos) && board.isEmpty(pos);
        }

        // Checks if pawn can capture on given square
        private bool CanAttack(Position pos, Board board)
        {
            if (!Board.IsInside(pos) || board.isEmpty(pos))
            {
                return false;
            }

            return board[pos].Color != Color;
        }

        // Generates all possible promotion moves (Q, R, B, N)
        private static IEnumerable<Move> PromotionMoves(Position from, Position to)
        {
            yield return new PawnPromotion(from, to, Piece_Type.Queen);
            yield return new PawnPromotion(from, to, Piece_Type.Rook);
            yield return new PawnPromotion(from, to, Piece_Type.Bishop);
            yield return new PawnPromotion(from, to, Piece_Type.Knight);
        }

        // Forward moves (1 or 2 squares)
        private IEnumerable<Move> ForwardMoves(Position from, Board board)
        {
            Position oneMovePos = from + forward;

            // Single forward move
            if (CanMoveTo(oneMovePos, board))
            {
                // Promotion if last rank reached
                if (oneMovePos.Row == 0 || oneMovePos.Row == 7)
                {
                    foreach (Move promotionMove in PromotionMoves(from, oneMovePos))
                    {
                        yield return promotionMove;
                    }
                }
                else
                {
                    yield return new NormalMove(from, oneMovePos);
                }

                // Double move (only if pawn has not moved yet)
                Position twoMovesPos = oneMovePos + forward;

                if (!Has_Moved && CanMoveTo(twoMovesPos, board))
                {
                    yield return new DoublePawn(from, twoMovesPos);
                }
            }
        }

        // Diagonal captures
        private IEnumerable<Move> DiagonalMoves(Position from, Board board)
        {
            foreach (Direction dir in new Direction[] { Direction.West, Direction.East })
            {
                Position to = from + forward + dir;
                
                if(to== board.GetPawmSkipPos(Color.Opponent()))
                {
                    yield return new EnPassant(from, to);
                }

                if (CanAttack(to, board))
                {
                    // Promotion on capture
                    if (to.Row == 0 || to.Row == 7)
                    {
                        foreach (Move promotionMove in PromotionMoves(from, to))
                        {
                            yield return promotionMove;
                        }
                    }
                    else
                    {
                        yield return new NormalMove(from, to);
                    }
                }
            }
        }

        // Returns all possible pawn moves
        public override IEnumerable<Move> GetMoves(Position from, Board board)
        {
            return ForwardMoves(from, board).Concat(DiagonalMoves(from, board));
        }

        // Checks if pawn can capture the king (used for check detection)
        public override bool canCaptureKing(Position from, Board board)
        {
            return DiagonalMoves(from, board).Any(move =>
            {
                Piece piece = board[move.ToPos];
                return piece != null && piece.Type == Piece_Type.King;
            });
        }
    }
}