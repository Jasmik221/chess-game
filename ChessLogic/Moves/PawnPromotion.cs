using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public class PawnPromotion : Move
    {
        // Identifies this move as a pawn promotion
        public override MoveType Type => MoveType.PawnPromotion;

        // Starting position of the pawn
        public override Position FromPos { get; }

        // Target position (last rank)
        public override Position ToPos { get; }

        // Type of piece the pawn will be promoted to
        public PieceType PromotionType { get; }

        public PawnPromotion(Position from, Position to, PieceType promotionType)
        {
            FromPos = from;
            ToPos = to;
            PromotionType = promotionType;
        }

        // Creates a new piece based on selected promotion type
        private Piece CreatePromPiece(Player color)
        {
            return PromotionType switch
            {
                PieceType.Queen => new Queen(color),
                PieceType.Rook => new Rook(color),
                PieceType.Bishop => new Bishop(color),
                PieceType.Knight => new Knight(color),
                _ => throw new ArgumentException("Invalid promotion type")
            };
        }

        public override bool Execute(Board board)
        {
            // Get the pawn from starting position
            Piece pawn = board[FromPos]
                ?? throw new InvalidOperationException("The source square is empty.");

            // Remove pawn from the board
            board[FromPos] = null;

            // Create the new promoted piece
            Piece promotionPiece = CreatePromPiece(pawn.Color);

            // Place the promoted piece on target square
            board[ToPos] = promotionPiece;
            return true;
        }
    }
}
