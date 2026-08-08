using ChessLogic;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SzachyUi
{
    public partial class GameOverMenu : UserControl
    {
        // event used to tell MainWindow what user clicked (restart / exit)
        public event Action<Option>? OptionSelect;

        public GameOverMenu(GameState gameState)
        {
            InitializeComponent();

            // get final result from game
            Result result = gameState.Result
                ?? throw new InvalidOperationException("The game has not ended yet.");

            // display winner + reason
            WinnerText.Text = GetWinnerText(result.Winner);
            ReasonText.Text = GetReasonText(result.Reason, gameState.CurrentPlayer);
        }

        private static string GetWinnerText(Player winner)
        {
            return winner switch
            {
                Player.White => "White WINS",
                Player.Black => "Black WINS",
                _ => "Draw",
            };
        }

        // converts game ending reason into readable text
        private static string GetReasonText(FinishGameReason reason, Player currentPlayer)
        {
            return reason switch
            {
                FinishGameReason.StaleMate => $"STALEMATE – {Playerstring(currentPlayer)} CAN'T MOVE",
                FinishGameReason.CheckMate => $"CHECKMATE – {Playerstring(currentPlayer)} CAN'T MOVE",
                FinishGameReason.FiftyMoveRule => "FIFTY-MOVE RULE",
                FinishGameReason.InsufficientMaterial => "INSUFFICIENT MATERIAL",
                FinishGameReason.ThreefoldRepetition => "THREEFOLD REPETITION",
                _ => ""
            };
        }

        // simple helper to print player name
        private static string Playerstring(Player player)
        {
            return player switch
            {
                Player.White => "White ",
                Player.Black => "Black ",
                _ => "",
            };
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            // notify MainWindow that user wants restart
            OptionSelect?.Invoke(Option.Restart);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            // notify MainWindow that user wants to exit
            OptionSelect?.Invoke(Option.Exit);
        }
    }
}
