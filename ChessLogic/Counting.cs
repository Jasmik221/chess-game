using System;
using System.Collections.Generic;

namespace ChessLogic
{
    public class Counting// Tracks how many pieces of each type each player has on the board
    {
        private readonly Dictionary<PieceType, int> WhitepieceCounts = new();
        private readonly Dictionary<PieceType, int> BlackpieceCounts = new();

        public int  TotalCount { get; private set; }

        public Counting()// Initializes counts to 0 for all piece types
        {
            foreach (PieceType type in Enum.GetValues(typeof(PieceType)))
            {
                WhitepieceCounts[type] = 0;
                BlackpieceCounts[type] = 0;
            }
        }
        public void Increment(Player color, PieceType type)// Increments the count for the given piece type and player color
        {
            if (color == Player.White)
            {
                WhitepieceCounts[type]++;
            }
            else if (color == Player.Black)
            {
                BlackpieceCounts[type]++;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(color), color, "A piece must be white or black.");
            }
            TotalCount++;
        }
        public int White(PieceType type) => WhitepieceCounts[type];
        public int Black(PieceType type) => BlackpieceCounts[type];
    }
}
