using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    internal class Bishop : Piece

    {
        public override Piece_Type Type => Piece_Type.Pawn;
        public override Player Color { get; }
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
    }
}
