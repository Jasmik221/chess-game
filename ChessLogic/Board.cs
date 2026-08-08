using ChessLogic;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ChessLogic
{
    public class Board
    {
        private readonly Piece?[,] pieces = new Piece?[8, 8];

        // stores en passant square for each player (if available)
        private readonly Dictionary<Player, Position?> pawnSkipPositions = new()
        {
            {Player.White, null },
            {Player.Black, null  },
        };

        // access board like board[row, col]
        public Piece? this[int row, int col]
        {
            get { return pieces[row, col]; }
            set { pieces[row, col] = value; }
        }

        // access board like board[pos]
        public Piece? this[Position pos]
        {
            get { return this[pos.Row, pos.Column]; }
            set { this[pos.Row, pos.Column] = value; }
        }

        public Position? GetPawnSkipPos(Player player)// returns en passant square for given player (if available)
        {
            return pawnSkipPositions[player];
        }

        public void SetPawnSkipPos(Player player, Position? pos)// sets en passant square for given player
        {
            pawnSkipPositions[player] = pos;
        }

        public static Board Initial()// creates initial board setup with pieces in starting positions
        {
            Board board = new Board();
            board.AddStartPieces();
            return board;
        }

        public Board Copy()
        {
            Board copy = new Board();

            foreach (Position pos in PiecePositions())
            {
                copy[pos] = this[pos]!.Copy();
            }

            copy.SetPawnSkipPos(Player.White, GetPawnSkipPos(Player.White));
            copy.SetPawnSkipPos(Player.Black, GetPawnSkipPos(Player.Black));

            return copy;
        }

        private void AddStartPieces()
        {
            // black pieces
            this[0, 0] = new Rook(Player.Black);
            this[0, 1] = new Knight(Player.Black);
            this[0, 2] = new Bishop(Player.Black);
            this[0, 3] = new Queen(Player.Black);
            this[0, 4] = new King(Player.Black);
            this[0, 5] = new Bishop(Player.Black);
            this[0, 6] = new Knight(Player.Black);
            this[0, 7] = new Rook(Player.Black);

            // white pieces
            this[7, 0] = new Rook(Player.White);
            this[7, 1] = new Knight(Player.White);
            this[7, 2] = new Bishop(Player.White);
            this[7, 3] = new Queen(Player.White);
            this[7, 4] = new King(Player.White);
            this[7, 5] = new Bishop(Player.White);
            this[7, 6] = new Knight(Player.White);
            this[7, 7] = new Rook(Player.White);

            // pawns
            for (int i = 0; i < 8; i++)
            {
                this[1, i] = new Pawn(Player.Black);
                this[6, i] = new Pawn(Player.White);
            }
        }

        public static bool IsInside(Position pos)
        {
            return pos.Row >= 0 && pos.Row < 8 &&
                   pos.Column >= 0 && pos.Column < 8;
        }

        public bool IsEmpty(Position pos)
        {
            return this[pos] == null;
        }

        // all squares that contain any piece
        public IEnumerable<Position> PiecePositions()// used for iterating over pieces on the board
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Position pos = new Position(r, c);

                    if (!IsEmpty(pos))
                    {
                        yield return pos;
                    }
                }
            }
        }

        // positions of pieces belonging to given player
        public IEnumerable<Position> PiecePositionsFor(Player player)
        {
            return PiecePositions().Where(pos => this[pos]!.Color == player);
        }

        public bool IsInCheck(Player player)
        {
            // check if any enemy piece can attack king
            return PiecePositionsFor(player.Opponent()).Any(pos =>
            {
                Piece piece = this[pos]!;
                return piece.canCaptureKing(pos, this);
            });
        }
        public Counting CountPieces()// Counts how many pieces of each type each player has on the board (used for insufficient material detection)
        {
            Counting counting = new Counting();
            foreach (Position pos in PiecePositions())
            {
                Piece piece = this[pos]!;
                counting.Increment(piece.Color, piece.Type);
            }
            return counting;
        }
        public bool InsufficientMaterial()// checks if game ended due to insufficient material (no checkmate possible)
        {
            Counting counting = CountPieces();
            // king vs king
            if (counting.TotalCount == 2)
            {
                return true;
            }
            // king + bishop vs king
            if (counting.TotalCount == 3 &&
                (counting.White(PieceType.Bishop) == 1 || counting.Black(PieceType.Bishop) == 1))
            {
                return true;
            }
            // king + knight vs king
            if (counting.TotalCount == 3 &&
                (counting.White(PieceType.Knight) == 1 || counting.Black(PieceType.Knight) == 1))
            {
                return true;
            }
            int bishopCount = counting.White(PieceType.Bishop) + counting.Black(PieceType.Bishop);

            // Only kings and bishops remain, and every bishop moves on the same square color.
            if (bishopCount > 0 && counting.TotalCount == bishopCount + 2)
            {
                return PiecePositions()
                    .Where(pos => this[pos]!.Type == PieceType.Bishop)
                    .Select(pos => pos.SquareColor())
                    .Distinct()
                    .Count() == 1;
            }

            return false;


        }
        private bool IsUnmovedKingAndRook(Player player, Position kingPos, Position rookPos)// checks if given positions contain unmoved king and rook
        {
            Piece? king = this[kingPos];
            Piece? rook = this[rookPos];
            return king != null && king.Color == player && king.Type == PieceType.King && !king.HasMoved &&
                   rook != null && rook.Color == player && rook.Type == PieceType.Rook && !rook.HasMoved;
        }

        public bool CastleRightKS(Player player)
        {
            return player switch
            {
                Player.White => IsUnmovedKingAndRook(player, new Position(7, 4), new Position(7, 7)),
                Player.Black => IsUnmovedKingAndRook(player, new Position(0, 4), new Position(0, 7)),
                _ => false
            };
        }

        public bool CastleRightQS(Player player)
        {
            return player switch
            {
                Player.White => IsUnmovedKingAndRook(player, new Position(7, 4), new Position(7, 0)),
                Player.Black => IsUnmovedKingAndRook(player, new Position(0, 4), new Position(0, 0)),
                _ => false
            };
        }
        private bool HasPawnInPosition(Player player, Position[] pawnPositions, Position skipPos)
        {
            foreach (Position pos in pawnPositions.Where(IsInside))
            {
                Piece? piece = this[pos];

                if (piece == null || piece.Color != player || piece.Type != PieceType.Pawn)
                {
                    continue;
                }

                EnPassant move = new EnPassant(pos, skipPos);

                if (move.IsLegal(this))
                {
                    return true;
                }
            }

            return false;
        }

        public bool CanCaptureEnPassant(Player player)
        {
            Position? skipPos = GetPawnSkipPos(player.Opponent());

            if (skipPos == null)
            {
                return false;
            }

            Position[] pawnPositions = player switch
            {
                Player.White => new Position[] { skipPos + Direction.SouthWest, skipPos + Direction.SouthEast },
                Player.Black => new Position[] { skipPos + Direction.NorthWest, skipPos + Direction.NorthEast },
                _ => Array.Empty<Position>()
            };

            return HasPawnInPosition(player, pawnPositions, skipPos);
        }
    }
}
