using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public class Result
    {
        public Player Winner { get; }
        public FinishGameReason Reason { get; }
        public Result(Player winner, FinishGameReason reason)
        {
            Winner = winner;
            Reason = reason;
        }
    
    public static Result Win(Player winner)
        {
            return new Result(winner, FinishGameReason.CheckMate);
        
        }
        public static Result draw(FinishGameReason reason)
        {
            return new Result(Player.None, reason);
        }
    }
}
