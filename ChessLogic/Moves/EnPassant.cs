using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public class EnPassant : Move
    {
        public override MoveType Type => MoveType.EnPassant;

        public override Position FromPos { get; }
        public override Position ToPos { get; }

        // position of pawn that will be captured (not the target square!)
        private readonly Position capturePos;

        public EnPassant(Position from, Position to)
        {
            FromPos = from;
            ToPos = to;

            // captured pawn is on same row as starting pawn, but in target column
            capturePos = new Position(from.Row, to.Column);
        }

        public override bool Execute(Board board)
        {
            // move pawn diagonally as usual
            new NormalMove(FromPos, ToPos).Execute(board);

            // remove captured pawn from its original square
            board[capturePos] = null;

            return true;
        }
    }
}