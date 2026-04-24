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
        public IEnumerable<Move> LegalMovesForPiece(Position pos)// Returns an empty list if the piece at the given position does not belong to
                                                                 // the current player or if there is no piece at that position.
        {
            if (Board.isEmpty(pos) || Board[pos].Color != Current_Player)
            {
                return Enumerable.Empty<Move>();
            }

            Piece piece = Board[pos];
            IEnumerable<Move> moveCandidates = piece.GetMoves(pos, Board);
            return piece.GetMoves(pos, Board);
        }

        public void MakeMove(Move move)// Executes the given move and updates the current player. Assumes that the move is legal.
        {
            move.Execute(Board);
            Current_Player = Current_Player.Opponent();
        }
    }
}
