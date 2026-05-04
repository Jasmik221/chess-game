using ChessLogic;
using System;
using System.Linq;
using System.Net.NetworkInformation;
using Xunit;

namespace ChessLogic.Tests
{
    public class GameStateTests
    {
        [Fact]
        public void MakeMove_ShouldSwitchPlayer()
        {
            Board board = Board.Initial();
            GameState game = new GameState(board, Player.White);

            Move move = new NormalMove(new Position(6, 4), new Position(4, 4)); // e2 → e4

            game.MakeMove(move);

            Assert.Equal(Player.Black, game.CurrentPlayer);
        }

        [Fact]
        public void LegalMovesForPiece_ShouldNotContainIllegalPawnMove()
        {
            Board board = Board.Initial();
            GameState game = new GameState(board, Player.White);

            Position from = new Position(6, 4); // e2
            Position illegalTo = new Position(2, 4); // e6

            bool containsIllegalMove = game.LegalMovesForPiece(from)
                .Any(move => move.ToPos.Equals(illegalTo));

            Assert.False(containsIllegalMove);
        }

        [Fact]
        public void AllLegalMovesFor_ShouldReturnMoves()
        {
            Board board = Board.Initial();
            GameState game = new GameState(board, Player.White);

            var moves = game.AllLegalMovesFor(Player.White);

            Assert.NotEmpty(moves);
        }

        [Fact]
        
        public void NewGame_ShouldNotBeGameOver()
        {
            Board board = Board.Initial();
            GameState game = new GameState(board, Player.White);

            Assert.False(game.IsGameOver());
            Assert.Null(game.Result);
        }

        [Fact]
        public void Game_ShouldDetectInsufficientMaterial()
        {
            Board board = new Board();

            board[0, 0] = new King(Player.Black);
            board[7, 7] = new King(Player.White);

            GameState game = new GameState(board, Player.White);

            // wymuszenie sprawdzenia końca gry
            var moves = game.AllLegalMovesFor(Player.White).ToList();

            Assert.True(board.InsufficientMaterial());
        }
    }
}