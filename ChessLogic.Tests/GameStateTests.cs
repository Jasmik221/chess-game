using ChessLogic;
using Xunit;

namespace ChessLogic.Tests;

public class GameStateTests
{
    [Fact]
    public void MakeMove_ShouldSwitchPlayerAndPreserveDoublePawnState()
    {
        GameState game = new(Board.Initial(), Player.White);

        Play(game, new Position(6, 4), new Position(4, 4), MoveType.DoublePawn);

        Assert.Equal(Player.Black, game.CurrentPlayer);
        Assert.Equal(new Position(5, 4), game.Board.GetPawnSkipPos(Player.White));
    }

    [Fact]
    public void MakeMove_ShouldRejectGeometricallyInvalidMove()
    {
        GameState game = new(Board.Initial(), Player.White);
        Move teleport = new NormalMove(new Position(7, 0), new Position(4, 0));

        Assert.Throws<InvalidOperationException>(() => game.MakeMove(teleport));
    }

    [Fact]
    public void MakeMove_ShouldRejectMoveByWrongPlayer()
    {
        GameState game = new(Board.Initial(), Player.White);
        Move blackMove = new NormalMove(new Position(1, 0), new Position(2, 0));

        Assert.Throws<InvalidOperationException>(() => game.MakeMove(blackMove));
    }

    [Fact]
    public void LegalMovesForPiece_ShouldRejectCoordinatesOutsideBoard()
    {
        GameState game = new(Board.Initial(), Player.White);

        Assert.Empty(game.LegalMovesForPiece(new Position(-1, 0)));
    }

    [Fact]
    public void EnPassant_ShouldMoveCapturingPawnAndRemoveCapturedPawn()
    {
        Board board = BoardWithKings();
        board[6, 4] = new Pawn(Player.White);
        board[4, 3] = new Pawn(Player.Black) { HasMoved = true };
        GameState game = new(board, Player.White);

        Play(game, new Position(6, 4), new Position(4, 4), MoveType.DoublePawn);
        Play(game, new Position(4, 3), new Position(5, 4), MoveType.EnPassant);

        Assert.Null(board[4, 4]);
        Piece pawn = Assert.IsType<Pawn>(board[5, 4]);
        Assert.Equal(Player.Black, pawn.Color);
    }

    [Fact]
    public void Castling_ShouldMoveKingAndOwnRook()
    {
        Board board = BoardWithKings();
        board[7, 7] = new Rook(Player.White);
        GameState game = new(board, Player.White);

        Play(game, new Position(7, 4), new Position(7, 6), MoveType.CastleKS);

        Assert.IsType<King>(board[7, 6]);
        Piece rook = Assert.IsType<Rook>(board[7, 5]);
        Assert.Equal(Player.White, rook.Color);
        Assert.Null(board[7, 4]);
        Assert.Null(board[7, 7]);
    }

    [Fact]
    public void Castling_ShouldNotUseOpponentRook()
    {
        Board board = BoardWithKings();
        board[7, 7] = new Rook(Player.Black);
        GameState game = new(board, Player.White);

        Assert.DoesNotContain(
            game.LegalMovesForPiece(new Position(7, 4)),
            move => move.Type == MoveType.CastleKS);
    }

    [Fact]
    public void Promotion_ShouldCreateSelectedPiece()
    {
        Board board = BoardWithKings();
        board[1, 0] = new Pawn(Player.White) { HasMoved = true };
        GameState game = new(board, Player.White);
        Move promotion = new PawnPromotion(
            new Position(1, 0),
            new Position(0, 0),
            PieceType.Queen);

        game.MakeMove(promotion);

        Piece queen = Assert.IsType<Queen>(board[0, 0]);
        Assert.Equal(Player.White, queen.Color);
        Assert.Null(board[1, 0]);
    }

    [Fact]
    public void Game_ShouldDetectFoolsMate()
    {
        GameState game = new(Board.Initial(), Player.White);

        Play(game, new Position(6, 5), new Position(5, 5)); // f2-f3
        Play(game, new Position(1, 4), new Position(3, 4), MoveType.DoublePawn); // e7-e5
        Play(game, new Position(6, 6), new Position(4, 6), MoveType.DoublePawn); // g2-g4
        Play(game, new Position(0, 3), new Position(4, 7)); // Qd8-h4#

        Assert.True(game.IsGameOver());
        Assert.Equal(Player.Black, game.Result?.Winner);
        Assert.Equal(FinishGameReason.CheckMate, game.Result?.Reason);
    }

    [Fact]
    public void MakeMove_ShouldRejectMovesAfterGameEnds()
    {
        GameState game = new(Board.Initial(), Player.White);
        PlayFoolsMate(game);

        Move moveAfterMate = new NormalMove(new Position(6, 0), new Position(5, 0));

        Assert.Throws<InvalidOperationException>(() => game.MakeMove(moveAfterMate));
    }

    [Fact]
    public void Game_ShouldDetectThreefoldRepetition()
    {
        GameState game = new(Board.Initial(), Player.White);

        for (int cycle = 0; cycle < 2; cycle++)
        {
            Play(game, new Position(7, 6), new Position(5, 5)); // Ng1-f3
            Play(game, new Position(0, 6), new Position(2, 5)); // Ng8-f6
            Play(game, new Position(5, 5), new Position(7, 6)); // Nf3-g1
            Play(game, new Position(2, 5), new Position(0, 6)); // Nf6-g8
        }

        Assert.True(game.IsGameOver());
        Assert.Equal(FinishGameReason.ThreefoldRepetition, game.Result?.Reason);
    }

    private static Board BoardWithKings()
    {
        Board board = new();
        board[7, 4] = new King(Player.White);
        board[0, 4] = new King(Player.Black);
        return board;
    }

    private static void Play(
        GameState game,
        Position from,
        Position to,
        MoveType? expectedType = null)
    {
        IEnumerable<Move> matches = game.LegalMovesForPiece(from)
            .Where(move => move.ToPos == to &&
                           (expectedType is null || move.Type == expectedType));

        game.MakeMove(Assert.Single(matches));
    }

    private static void PlayFoolsMate(GameState game)
    {
        Play(game, new Position(6, 5), new Position(5, 5));
        Play(game, new Position(1, 4), new Position(3, 4), MoveType.DoublePawn);
        Play(game, new Position(6, 6), new Position(4, 6), MoveType.DoublePawn);
        Play(game, new Position(0, 3), new Position(4, 7));
    }
}
