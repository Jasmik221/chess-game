using ChessLogic;
using Xunit;

namespace ChessLogic.Tests;

public class BoardTests
{
    [Theory]
    [InlineData(7, Player.White)]
    [InlineData(0, Player.Black)]
    public void Initial_ShouldPlaceKingsOnStartingPositions(int row, Player player)
    {
        Board board = Board.Initial();

        Piece piece = Assert.IsType<King>(board[new Position(row, 4)]);

        Assert.Equal(player, piece.Color);
    }

    [Fact]
    public void Copy_ShouldCreateIndependentPieceInstances()
    {
        Board board = Board.Initial();

        Board copy = board.Copy();

        Assert.NotSame(board, copy);
        Assert.NotSame(board[new Position(7, 4)], copy[new Position(7, 4)]);
        Assert.Equal(PieceType.King, copy[new Position(7, 4)]?.Type);
    }

    [Fact]
    public void Copy_ShouldCopyPawnSkipPosition()
    {
        Board board = Board.Initial();
        Position skipPosition = new(3, 4);
        board.SetPawnSkipPos(Player.White, skipPosition);

        Board copy = board.Copy();

        Assert.Equal(skipPosition, copy.GetPawnSkipPos(Player.White));
    }

    [Theory]
    [InlineData(4, 4, true)]
    [InlineData(-1, 4, false)]
    [InlineData(8, 4, false)]
    [InlineData(4, -1, false)]
    [InlineData(4, 8, false)]
    public void IsInside_ShouldValidateBoardCoordinates(int row, int column, bool expected)
    {
        Assert.Equal(expected, Board.IsInside(new Position(row, column)));
    }

    [Fact]
    public void IsEmpty_ShouldReturnTrueForEmptySquare()
    {
        Assert.True(Board.Initial().IsEmpty(new Position(4, 4)));
    }

    [Fact]
    public void InsufficientMaterial_ShouldDetectKingsOnly()
    {
        Board board = BoardWithKings();

        Assert.True(board.InsufficientMaterial());
    }

    [Fact]
    public void InsufficientMaterial_ShouldDetectBishopsOnSameColor()
    {
        Board board = BoardWithKings();
        board[7, 2] = new Bishop(Player.White); // c1, dark square
        board[0, 5] = new Bishop(Player.Black); // f8, dark square

        Assert.True(board.InsufficientMaterial());
    }

    [Fact]
    public void InsufficientMaterial_ShouldNotDetectBishopsOnOppositeColors()
    {
        Board board = BoardWithKings();
        board[7, 2] = new Bishop(Player.White); // c1, dark square
        board[0, 2] = new Bishop(Player.Black); // c8, light square

        Assert.False(board.InsufficientMaterial());
    }

    [Fact]
    public void CastleRight_ShouldRejectOpponentRook()
    {
        Board board = BoardWithKings();
        board[7, 7] = new Rook(Player.Black);

        Assert.False(board.CastleRightKS(Player.White));
    }

    private static Board BoardWithKings()
    {
        Board board = new();
        board[7, 4] = new King(Player.White);
        board[0, 4] = new King(Player.Black);
        return board;
    }
}
