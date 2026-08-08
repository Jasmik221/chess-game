using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    internal class DoublePawn : Move
    {
        public override MoveType Type => MoveType.DoublePawn;
        public override Position FromPos { get; }
        public override Position ToPos { get; }

        // square that pawn "passes through" (used for en passant)
        private readonly Position skippedPos;

        public DoublePawn(Position from, Position to)
        {
            FromPos = from;
            ToPos = to;

            // calculate middle square between from and to
            skippedPos = new Position((from.Row + to.Row) / 2, from.Column);
        }

        public override bool Execute(Board board)
        {
            Piece pawn = board[FromPos]
                ?? throw new InvalidOperationException("The source square is empty.");
            Player player = pawn.Color;

            // store position for possible en passant capture
            board.SetPawnSkipPos(player, skippedPos);

            // move pawn normally after setting en passant state
            new NormalMove(FromPos, ToPos).Execute(board);

            return true;
        }
    }
}
