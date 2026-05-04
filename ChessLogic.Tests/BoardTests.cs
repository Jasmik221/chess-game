using ChessLogic;
using Xunit;

namespace ChessLogic.Tests
{
    public class BoardTests
    {
        [Fact]
        public void Initial_ShouldPlaceWhiteKingOnStartingPosition()
        {
            Board board = Board.Initial();

            Piece piece = board[new Position(7, 4)];

            Assert.NotNull(piece);
            Assert.Equal(PieceType.King, piece.Type);
            Assert.Equal(Player.White, piece.Color);
        }

        [Fact]
        public void Initial_ShouldPlaceBlackKingOnStartingPosition()
        {
            Board board = Board.Initial();

            Piece piece = board[new Position(0, 4)];

            Assert.NotNull(piece);
            Assert.Equal(PieceType.King, piece.Type);
            Assert.Equal(Player.Black, piece.Color);
        }

        [Fact]
        public void Copy_ShouldCopyPieces()
        {
            Board board = Board.Initial();

            Board copy = board.Copy();

            Assert.NotSame(board, copy);
            Assert.NotNull(copy[new Position(7, 4)]);
            Assert.Equal(PieceType.King, copy[new Position(7, 4)].Type);
        }

        [Fact]
        public void Copy_ShouldCreateNewPieceInstances()
        {
            Board board = Board.Initial();

            Board copy = board.Copy();

            Assert.NotSame(board[new Position(7, 4)], copy[new Position(7, 4)]);
        }

        [Fact]
        public void Copy_ShouldCopyPawnSkipPosition()
        {
            Board board = Board.Initial();
            Position skipPosition = new Position(3, 4);

            board.SetPawnSkipPos(Player.White, skipPosition);

            Board copy = board.Copy();

            Assert.Equal(skipPosition, copy.GetPawnSkipPos(Player.White));
        }

        [Fact]
        public void IsInside_ShouldReturnTrue_ForValidPosition()
        {
            Position position = new Position(4, 4);

            bool result = Board.IsInside(position);

            Assert.True(result);
        }

        [Fact]
        public void IsInside_ShouldReturnFalse_ForInvalidPosition()
        {
            Position position = new Position(-1, 4);

            bool result = Board.IsInside(position);

            Assert.False(result);
        }

        [Fact]
        public void IsEmpty_ShouldReturnTrue_ForEmptySquare()
        {
            Board board = Board.Initial();

            bool result = board.IsEmpty(new Position(4, 4));

            Assert.True(result);
        }
    }
}