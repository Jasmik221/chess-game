using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ChessLogic
{
    public class GameState
    {
        // holds current board state (positions of all pieces)
        public Board Board { get; }

        // player whose turn it currently is
        public Player CurrentPlayer { get; private set; }

        // result of the game; null means game is still ongoing
        public Result Result { get; private set; } = null;

        private int noCaptureOrPawnMoveCount = 0; // counts moves without captures or pawn moves (for 50-move rule)
        private string stateString; // string representation of current state (for threefold repetition)
        private readonly Dictionary<string, int> stateHistory = new Dictionary<string, int>(); // tracks occurrences of each state
        // constructor sets initial board and starting player
        public GameState(Board board, Player current_Player)
        {
            Board = board;
            CurrentPlayer = current_Player;
            stateString = new StateString(CurrentPlayer, Board).ToString();
            stateHistory[stateString] = 1;
        }

        // returns all legal moves for a piece at given position
        public IEnumerable<Move> LegalMovesForPiece(Position pos)
        {
            // if square is empty or piece belongs to opponent → no moves
            if (Board.IsEmpty(pos) || Board[pos].Color != CurrentPlayer)
            {
                return Enumerable.Empty<Move>();
            }

            Piece piece = Board[pos];

            // generate all possible moves for this piece
            IEnumerable<Move> moveCandidates = piece.GetMoves(pos, Board);

            // filter:
            // - remove moves that "capture" king (not allowed)
            // - remove moves that are illegal (e.g. leave king in check)
            return moveCandidates
                .Where(move => !CapturesKing(move))
                .Where(move => move.IsLegal(Board));
        }

        // checks if move tries to capture a king (should never happen)
        private bool CapturesKing(Move move)
        {
            Piece piece = Board[move.ToPos];
            return piece != null && piece.Type == PieceType.King;
        }

        // executes move and switches player
        public void MakeMove(Move move)
        {
            Board.SetPawnSkipPos(CurrentPlayer, null);

            bool captureOrPawnMove = move.Execute(Board);

            if (captureOrPawnMove)
            {
                noCaptureOrPawnMoveCount = 0;
                stateHistory.Clear();
            }
            else
            {
                noCaptureOrPawnMoveCount++;
            }

            CurrentPlayer = CurrentPlayer.Opponent();

            UpdateStateString();

            CheckForGameEnd();
        }

        // returns all legal moves for given player
        public IEnumerable<Move> AllLegalMovesFor(Player player)
        {
            // get all positions of player's pieces and generate moves
            IEnumerable<Move> moveCandiates = Board.PiecePositionsFor(player).SelectMany(pos =>
            {
                Piece piece = Board[pos];
                return piece.GetMoves(pos, Board);
            });

            // keep only legal moves
            return moveCandiates.Where(move => move.IsLegal(Board));
        }

        // checks if game ended (checkmate, stalemate, insufficient material)
        private void CheckForGameEnd()
        {
            // no legal moves available
            if (!AllLegalMovesFor(CurrentPlayer).Any())
            {
                if (Board.IsInCheck(CurrentPlayer))
                {
                    // player is in check and cannot move → checkmate
                    Result = Result.Win(CurrentPlayer.Opponent());
                }
                else
                {
                    // no check but no moves → stalemate (draw)
                    Result = Result.Draw(FinishGameReason.StaleMate);
                }
            }
            // game can continue but no mating material exists
            else if (Board.InsufficientMaterial())
            {
                // draw because checkmate is impossible
                Result = Result.Draw(FinishGameReason.InsufficientMaterial);
            }
            else if (FiftyMoveRule())
            {
                Result = Result.Draw(FinishGameReason.FiftyMoveRule);
            }
            else if (ThreefoldRepetition())
            {
                Result = Result.Draw(FinishGameReason.ThreefoldRepetition);
            }
        }

        // returns true if game is finished
        public bool IsGameOver()
        {
            return Result != null;
        }

        private bool FiftyMoveRule()
        {
            return noCaptureOrPawnMoveCount >= 100; // 50 moves for each player = 100 half-moves
        }

        private void UpdateStateString()// This method updates the string representation of the current game state after each move. It generates a new state string based on the current player and board configuration, and updates the state history to track how many times this state has occurred. This is essential for detecting threefold repetition.
        {
            stateString = new StateString(CurrentPlayer, Board).ToString();

            if (!stateHistory.ContainsKey(stateString))// If this state has not been seen before, add it to the history with a count of 1. Otherwise, increment the count for this state.
            {
                stateHistory[stateString] = 1;
            }
            else
            {
                stateHistory[stateString]++;
            }
        }

        private bool ThreefoldRepetition()// This method checks if the current game state has occurred three or more times in the history. If it has, it returns true, indicating that the threefold repetition rule applies and the game should be declared a draw.
        {
            return stateHistory[stateString] >= 3;
        }
    }
}