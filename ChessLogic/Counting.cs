using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ChessLogic
{
    public class Counting// Tracks how many pieces of each type each player has on the board
    {
        private readonly Dictionary<Piece_Type, int> WhitepieceCounts = new();
        private readonly Dictionary<Piece_Type, int> BlackpieceCounts = new();

        public int  TotalCount { get; private set; }

        public Counting()// Initializes counts to 0 for all piece types
        {
            foreach (Piece_Type type in Enum.GetValues(typeof(Piece_Type)))
            {
                WhitepieceCounts[type] = 0;
                BlackpieceCounts[type] = 0;
            }
        }
        public void Increment(Player color, Piece_Type type)// Increments the count for the given piece type and player color
        {
            if (color == null) return;
            if (color == Player.White)
            {
                WhitepieceCounts[type]++;
            }
            else if(color == Player.Black) {
                BlackpieceCounts[type]++;
            }
            TotalCount++;
        }
        public int White(Piece_Type type) => WhitepieceCounts[type];
        public int Black(Piece_Type type) => BlackpieceCounts[type];
    }
}
