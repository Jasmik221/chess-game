using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
namespace ChessLogic
{
    internal class Rook : Piece

    {
        public override Piece_Type Type => Piece_Type.Rook;
        public override Player Color { get; }

        private static readonly Direction[] dirs = new Direction[] { Direction.North, Direction.East, Direction.South, Direction.West };
        public Rook(Player color)
        {
            Color = color;
        }
        public override Piece Copy()
        {
            Rook copy = new Rook(Color);
            copy.Has_Moved = Has_Moved;
            return copy;
        }
        public override IEnumerable<Move> GetMoves(Position from, Board board)
        {
            return MovePositionsInDir(from, board, dirs).Select(to => new NormalMove(from, to));
        }
    }

}
