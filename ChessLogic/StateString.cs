using System;
using System.Collections.Generic;
using System.Text;

namespace ChessLogic
{
    public class StateString// This class generates a string representation of the current game state, including piece placement, current player, castling rights, and en passant target square. This string can be used for detecting threefold repetition and other state-based rules.
    {
        private readonly StringBuilder sb = new StringBuilder();
        public StateString(Player currentPlayer, Board board)
        {
            // Add piece placement
            addPiecePlacement(board);
            sb.Append(' ');
            //Add current player
            addCurrentPlayer(currentPlayer);
            sb.Append(' ');
            // Add castling rights
            addCastlingRights(board);
            sb.Append(' ');
            //Add en passant target square
            addEnPassant(board, currentPlayer);
            sb.Append(' ');

        }
        public override string ToString()
        {
             return sb.ToString();
        }
        private static char PieceToChar(Piece piece)// This method converts a Piece object to its corresponding character representation for the state string. Uppercase letters represent white pieces, while lowercase letters represent black pieces.
        {
            char c = piece.Type switch
            {
                Piece_Type.Pawn => 'P',
                Piece_Type.Knight => 'N',
                Piece_Type.Bishop => 'B',
                Piece_Type.Rook => 'R',
                Piece_Type.Queen => 'Q',
                Piece_Type.King => 'K',
                _ => throw new ArgumentException("Invalid piece type")
            };
            return piece.Color == Player.White ? c : char.ToLower(c);
        }

        private void AddRow(Board board, int row)// This method adds the piece placement for a single row of the board to the state string. It counts consecutive empty squares and appends either the piece character or the count of empty squares as needed.
        {
            int emptyCount = 0;
            for (int col = 0; col < 8; col++)
            {
                Piece piece = board[row, col];
                if (piece == null)
                {
                    emptyCount++;
                }
                else
                {
                    if (emptyCount > 0)
                    {
                        sb.Append(emptyCount);
                        emptyCount = 0;
                    }
                    sb.Append(PieceToChar(piece));
                }
            }
            if (emptyCount > 0)
            {
                sb.Append(emptyCount);
            }
        }
        private void addPiecePlacement(Board board)
        {
            for (int row = 0; row < 8; row++)
            {
                AddRow(board, row);
                if (row < 7)
                {
                    sb.Append('/');
                }
            }

        }

        private void addCurrentPlayer(Player currentPlayer)// This method adds the current player's turn to the state string, using 'w' for white and 'b' for black.
        {
            sb.Append(currentPlayer == Player.White ? 'w' : 'b');
        }

        private void addCastlingRights(Board board)
        {
            bool castleKSW = board.CastleRightKS(Player.White);
            bool castleQSW = board.CastleRightQS(Player.White);
            bool castleKSB = board.CastleRightKS(Player.Black);
            bool castleQSB = board.CastleRightQS(Player.Black);
            if (!castleKSW && !castleQSW && !castleKSB && !castleQSB)
            {
                sb.Append('-');
            }
            else
            {
                if (castleKSW) sb.Append('K');
                if (castleQSW) sb.Append('Q');
                if (castleKSB) sb.Append('k');
                if (castleQSB) sb.Append('q');
            }
    
        }
        private void addEnPassant(Board board, Player currentPlayer)
        {
            if(!board.CanCaptureEnPassant(currentPlayer))
            {
                sb.Append('-');
                return;
            }
            Position pos = board.GetPawmSkipPos(currentPlayer.Opponent());
            char file = (char)('a' + pos.Column);
            int rank = 8- pos.Row;
            sb.Append(file);
            sb.Append(rank);
            // This method is a placeholder for adding en passant target square to the state string.
            // The actual implementation would depend on how the Board class tracks en passant possibilities.
        }

    }

}
