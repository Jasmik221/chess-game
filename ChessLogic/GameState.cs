using System;
using System.Collections.Generic;
using System.Linq;

namespace ChessLogic
{
    public class GameState
    {
        // Holds current board state.
        public Board Board { get; }

        // Player whose turn it currently is.
        public Player CurrentPlayer { get; private set; }

        // Null means game is still ongoing.
        public Result? Result { get; private set; }

        // Counts half-moves without captures or pawn moves.
        private int noCaptureOrPawnMoveCount = 0;

        // Current position representation used for threefold repetition.
        private string stateString;

        // Tracks how many times each position occurred.
        private readonly Dictionary<string, int> stateHistory = new Dictionary<string, int>();

        public GameState(Board board, Player currentPlayer)
        {
            Board = board;
            CurrentPlayer = currentPlayer;

            stateString = new StateString(CurrentPlayer, Board).ToString();
            stateHistory[stateString] = 1;
        }

        public IEnumerable<Move> LegalMovesForPiece(Position pos)
        {
            if (!Board.IsInside(pos) || Board[pos]?.Color != CurrentPlayer)
            {
                return Enumerable.Empty<Move>();
            }

            Piece piece = Board[pos]!;

            return piece.GetMoves(pos, Board)
                .Where(move => !CapturesKing(move))
                .Where(move => move.IsLegal(Board));
        }

        private bool CapturesKing(Move move)
        {
            Piece? piece = Board[move.ToPos];
            return piece != null && piece.Type == PieceType.King;
        }

        public void MakeMove(Move move)
        {
            ArgumentNullException.ThrowIfNull(move);

            if (IsGameOver())
            {
                throw new InvalidOperationException("The game is already over.");
            }

            Move? legalMove = LegalMovesForPiece(move.FromPos)
                .FirstOrDefault(candidate => MovesMatch(candidate, move));

            if (legalMove is null)
            {
                throw new InvalidOperationException("Illegal move.");
            }

            Board.SetPawnSkipPos(CurrentPlayer, null);

            bool captureOrPawnMove = legalMove.Execute(Board);

            if (captureOrPawnMove)
            {
                noCaptureOrPawnMoveCount = 0;

                // Previous positions cannot repeat after a capture or pawn move.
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

        private static bool MovesMatch(Move candidate, Move requested)
        {
            if (candidate.Type != requested.Type ||
                candidate.FromPos != requested.FromPos ||
                candidate.ToPos != requested.ToPos)
            {
                return false;
            }

            return candidate is not PawnPromotion candidatePromotion ||
                   requested is PawnPromotion requestedPromotion &&
                   candidatePromotion.PromotionType == requestedPromotion.PromotionType;
        }

        public IEnumerable<Move> AllLegalMovesFor(Player player)
        {
            IEnumerable<Move> moveCandidates = Board.PiecePositionsFor(player)
                .SelectMany(pos =>
                {
                    Piece piece = Board[pos]!;
                    return piece.GetMoves(pos, Board);
                });

            return moveCandidates
                .Where(move => !CapturesKing(move))
                .Where(move => move.IsLegal(Board));
        }

        private void CheckForGameEnd()
        {
            if (!AllLegalMovesFor(CurrentPlayer).Any())
            {
                if (Board.IsInCheck(CurrentPlayer))
                {
                    Result = Result.Win(CurrentPlayer.Opponent());
                }
                else
                {
                    Result = Result.Draw(FinishGameReason.StaleMate);
                }
            }
            else if (Board.InsufficientMaterial())
            {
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

        public bool IsGameOver()
        {
            return Result != null;
        }

        private bool FiftyMoveRule()
        {
            // 50 moves for each player = 100 half-moves.
            return noCaptureOrPawnMoveCount >= 100;
        }

        private void UpdateStateString()
        {
            stateString = new StateString(CurrentPlayer, Board).ToString();

            if (!stateHistory.ContainsKey(stateString))
            {
                stateHistory[stateString] = 1;
            }
            else
            {
                stateHistory[stateString]++;
            }
        }

        private bool ThreefoldRepetition()
        {
            return stateHistory[stateString] >= 3;
        }
    }
}
