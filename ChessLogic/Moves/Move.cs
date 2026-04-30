using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public abstract class Move
    {
        public abstract MoveType Type { get; }
        public abstract Position FromPos { get; }
        public abstract Position ToPos { get; }
        public abstract bool Execute(Board board);
    
    public virtual bool IsLegal(Board board)//Checks if the move is legal by executing it on a copy of the board and checking if the player is in check after the move
        {
            Player player = board[FromPos].Color;
            Board boardCopy = board.Copy();
            Execute(boardCopy);
            return !boardCopy.IsInCheck(player);
        }
    }

}
