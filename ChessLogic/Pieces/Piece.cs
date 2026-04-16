using ChessLogic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public abstract class Piece
    {
        public abstract Piece_Type Type {  get; }
        public abstract Player Color { get; }
        public bool Has_Moved { get; set; } = false;
        public abstract Piece Copy();

    }
}
