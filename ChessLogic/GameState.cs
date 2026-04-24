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
        public IEnumerable<Move> LegalMovesForPiece(Position pos)
        {
            if (Board.isEmpty(pos) || Board[pos].Color != Current_Player)
            {
                return Enumerable.Empty<Move>();
            }

            Piece piece = Board[pos];
            return piece.GetMoves(pos, Board);
        }

        public void MakeMove(Move move)
        {
            move.Execute(Board);
            Current_Player = Current_Player.Opponent();
        }
    }
}
