using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public class Castle : Move
    {
        public override MoveType Type { get; }
        public override Position FromPos { get; }
        public override Position ToPos { get; }

        private readonly Direction kingMoveDir;
        private readonly Position rookFromPos;
        private readonly Position rookToPos;

        public Castle(MoveType type, Position kingpos)
        {
            Type = type;
            FromPos = kingpos;

            // short castle: king goes right, rook jumps next to him
            if (type == MoveType.CastleKS)
            {
                kingMoveDir = Direction.East;
                rookFromPos = new Position(kingpos.Row, 7);
                rookToPos = new Position(kingpos.Row, 5);
                ToPos = new Position(kingpos.Row, 6);
            }
            // long castle: king goes left, rook jumps next to him
            else if (type == MoveType.CastleQS)
            {
                kingMoveDir = Direction.West;
                rookFromPos = new Position(kingpos.Row, 0);
                rookToPos = new Position(kingpos.Row, 3);
                ToPos = new Position(kingpos.Row, 2);
            }
            else
            {
                throw new ArgumentException("A castle move must be king-side or queen-side.", nameof(type));
            }
        }

        public override bool Execute(Board board)
        {
            // move king first
            new NormalMove(FromPos, ToPos).Execute(board);

            // then move rook
         
            new NormalMove(rookFromPos, rookToPos).Execute(board);
            return false;
        }

        public override bool IsLegal(Board board)
        {
            Piece king = board[FromPos]
                ?? throw new InvalidOperationException("The source square is empty.");
            Player player = king.Color;

            // king cannot castle while already in check
            if (board.IsInCheck(player))
            {
                return false;
            }

            Board boardCopy = board.Copy();
            Position kingPosInCopy = FromPos;

            // king cannot pass through or land on attacked squares
            for (int i = 0; i < 2; i++)
            {
                new NormalMove(kingPosInCopy, kingPosInCopy + kingMoveDir).Execute(boardCopy);
                kingPosInCopy += kingMoveDir;

                if (boardCopy.IsInCheck(player))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
