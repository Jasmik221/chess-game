using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
namespace ChessLogic
{
    public class GameState
    {
        public Board Board { get; }
        public Player Current_Player { get; private set; }
        public Result Result { get; private set; } = null;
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
            IEnumerable<Move> moveCandidates = piece.GetMoves(pos, Board);

            return moveCandidates
                .Where(move => !CapturesKing(move))
                .Where(move => move.IsLegal(Board));
        }

        private bool CapturesKing(Move move)
        {
            Piece piece = Board[move.ToPos];
            return piece != null && piece.Type == Piece_Type.King;
        }

        public void MakeMove(Move move)// Executes the given move and updates the current player. Assumes that the move is legal.
        {
            Board.SetPawnSkipPos(Current_Player, null);// null for only one chance to do EnPassant
            move.Execute(Board);
            Current_Player = Current_Player.Opponent();
            CheckForGameEnd();
        }
        public IEnumerable<Move> AllLegalMovesFor(Player player){
            IEnumerable<Move> moveCandiates = Board.PiecePositionsFor(player).SelectMany(pos =>
           {
               Piece piece = Board[pos];
               return piece.GetMoves(pos, Board);
           });
            return moveCandiates.Where(move => move.IsLegal(Board));
        }

        private void CheckForGameEnd()
        {
            if (!AllLegalMovesFor(Current_Player).Any())
            {
                if (Board.IsInCheck(Current_Player))
                {
                    Result = Result.Win(Current_Player.Opponent());
                }
                else
                {
                    Result = Result.draw(FinishGameReason.StaleMate);
                }
            }
        }
        public bool IsGameOver()
        {

            return Result != null;
        }
    }
}
