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
        public Player Current_Player { get; private set; }

        // result of the game; null means game is still ongoing
        public Result Result { get; private set; } = null;

        private int noCaptureOrPawnMoveCount = 0; // counts moves without captures or pawn moves (for 50-move rule)

        // constructor sets initial board and starting player
        public GameState(Board board, Player current_Player)
        {
            Board = board;
            Current_Player = current_Player;
        }

        // returns all legal moves for a piece at given position
        public IEnumerable<Move> LegalMovesForPiece(Position pos)
        {
            // if square is empty or piece belongs to opponent → no moves
            if (Board.isEmpty(pos) || Board[pos].Color != Current_Player)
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
            return piece != null && piece.Type == Piece_Type.King;
        }

        // executes move and switches player
        public void MakeMove(Move move)
        {
            // reset en passant possibility (valid only one move)
            Board.SetPawnSkipPos(Current_Player, null);
            bool captureOrPawnMove = move.Execute(Board);
            if (captureOrPawnMove)
            {
                noCaptureOrPawnMoveCount = 0; // reset counter if move was capture or pawn move
            }
            else
            {
                noCaptureOrPawnMoveCount++; // increment counter otherwise

            }

            // apply move on board
            move.Execute(Board);

            // change turn to opponent
            Current_Player = Current_Player.Opponent();

            // check if game ended after this move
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
            if (!AllLegalMovesFor(Current_Player).Any())
            {
                if (Board.IsInCheck(Current_Player))
                {
                    // player is in check and cannot move → checkmate
                    Result = Result.Win(Current_Player.Opponent());
                }
                else
                {
                    // no check but no moves → stalemate (draw)
                    Result = Result.draw(FinishGameReason.StaleMate);
                }
            }
            // game can continue but no mating material exists
            else if (Board.InsufficientMaterial())
            {
                // draw because checkmate is impossible
                Result = Result.draw(FinishGameReason.InsufficientMaterial);
            }
            else if (FiftyMoveRule())
            {
                Result = Result.draw(FinishGameReason.FiftyMoveRule);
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
    }
}