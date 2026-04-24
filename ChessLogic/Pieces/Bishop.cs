using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    internal class Bishop : Piece

    {
        public override Piece_Type Type => Piece_Type.Bishop;
        public override Player Color { get; }
        private static readonly Direction[] dirs = new Direction[] { Direction.NorthEast, Direction.SouthEast, Direction.SouthWest, Direction.NorthWest };
        public Bishop(Player color)
        {
            Color = color;
        }
        public override Piece Copy()
        {
            Bishop copy = new Bishop(Color);
            copy.Has_Moved = Has_Moved;
            return copy;
        }
        public override IEnumerable<Move> GetMoves(Position from, Board board)
        {
            return MovePositionsInDir(from, board, dirs).Select(to => new NormalMove(from, to));
        }
    }
}
