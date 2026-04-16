using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    internal class King : Piece

    {
        public override Piece_Type Type => Piece_Type.Pawn;
        public override Player Color { get; }
        public King(Player color)
        {
            Color = color;
        }
        public override Piece Copy()
        {
            King copy = new King(Color);
            copy.Has_Moved = Has_Moved;
            return copy;
        }
    }
}
