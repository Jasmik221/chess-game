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
        private readonly Piece_Type _promotionType;

        public PawnPromotion(Position from, Position to, Piece_Type promotionType)
        {
            FromPos = from;
            ToPos = to;
            _promotionType = promotionType;
        }

        // Creates a new piece based on selected promotion type
        private Piece CreatePromPiece(Player color)
        {
            return _promotionType switch
            {
                Piece_Type.Queen => new Queen(color),
                Piece_Type.Rook => new Rook(color),
                Piece_Type.Bishop => new Bishop(color),
                Piece_Type.Knight => new Knight(color),
                _ => throw new ArgumentException("Invalid promotion type")
            };
        }

        public override bool Execute(Board board)
        {
            // Get the pawn from starting position
            Piece pawn = board[FromPos];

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