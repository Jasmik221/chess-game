using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public class NormalMove : Move
    {
        public override MoveType Type => MoveType.Normal;
        public override Position FromPos { get; }
        public override Position ToPos { get; }

        public NormalMove(Position from, Position to)
        {
            FromPos = from;
            ToPos = to;
        }

        public override bool Execute(Board board)
        {
            Piece piece = board[FromPos];
            bool capture = !board.isEmpty(ToPos);
            board[ToPos] = piece;
            board[FromPos] = null;
            piece.Has_Moved = true;

            return capture || piece.Type == Piece_Type.Pawn;

        }
    }
}
