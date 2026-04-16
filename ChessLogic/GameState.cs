using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public class GameState
    {
        public Board Board { get; }
        public Player Current_Player { get; private set; }
        public GameState(Board board, Player current_Player)
        {
            Board = board;
            Current_Player = current_Player;
        }
    }
}
