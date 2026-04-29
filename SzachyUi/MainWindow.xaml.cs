using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ChessLogic;

namespace SzachyUi
{
    public partial class MainWindow : Window
    {
        // UI representation of pieces on the board
        private readonly Image[,] pieceImages = new Image[8, 8];

        // Highlight squares for possible moves
        private readonly Rectangle[,] highlights = new Rectangle[8, 8];

        // Maps destination square → move (used to execute move on click)
        private readonly Dictionary<Position, Move> moveCache = new Dictionary<Position, Move>();

        // Current game state (board + player turn)
        private GameState gameState;

        // Currently selected square
        private Position selectedPos = null;

        public MainWindow()
        {
            InitializeComponent();
            InitializeBoard();

            gameState = new GameState(Board.Initial(), Player.White);
            DrawBoard(gameState.Board);
        }

        // Creates UI grid for pieces and highlights
        private void InitializeBoard()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Image pieceImage = new Image
                    {
                        Stretch = Stretch.Uniform,
                        IsHitTestVisible = false // clicks go to board, not images
                    };

                    pieceImages[row, col] = pieceImage;
                    PieceGrid.Children.Add(pieceImage);

                    Rectangle highlight = new Rectangle
                    {
                        Fill = Brushes.Transparent,
                        IsHitTestVisible = false
                    };

                    highlights[row, col] = highlight;
                    HighlightGrid.Children.Add(highlight);
                }
            }
        }

        // Draws all pieces on the board
        private void DrawBoard(Board board)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece piece = board[r, c];
                    pieceImages[r, c].Source = Images.GetImage(piece);
                }
            }
        }

        // Handles click on the board
        private void BoardGrid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Ignore clicks when menu is visible (promotion/game over)
            if (IsMenuOnScreen())
            {
                return;
            }

            Point point = e.GetPosition(BoardGrid);
            Position pos = ToSquarePosition(point);

            if (selectedPos == null)
            {
                // Select piece
                OnFromPositionSelected(pos);
            }
            else
            {
                // Try to move selected piece
                OnToPositionSelected(pos);
            }
        }

        // Converts mouse position → board square coordinates
        private Position ToSquarePosition(Point point)
        {
            double squareSize = BoardGrid.ActualWidth / 8;
            int row = (int)(point.Y / squareSize);
            int col = (int)(point.X / squareSize);

            return new Position(row, col);
        }

        // Selects piece and shows possible moves
        private void OnFromPositionSelected(Position pos)
        {
            IEnumerable<Move> moves = gameState.LegalMovesForPiece(pos);

            if (moves.Any())
            {
                selectedPos = pos;
                CacheMoves(moves);
                ShowHighlights();
            }
        }

        // Handles move selection (destination square)
        private void OnToPositionSelected(Position pos)
        {
            selectedPos = null;
            HideHighlights();

            // Check if clicked square is a valid move
            if (moveCache.TryGetValue(pos, out Move move))
            {
              

                if (move.Type == MoveType.PawnPromotion)
                {
                    // Special handling for promotion
                    HandlePromotion(move.FromPos, move.ToPos);
                }
                else
                {
                    // Normal move
                    HandleMove(move);
                }
            }
        }

        // Handles pawn promotion UI and logic
        private void HandlePromotion(Position from, Position to)
        {
            // Temporarily move pawn visually
            pieceImages[to.Row, to.Column].Source =
                Images.GetImage(gameState.Current_Player, Piece_Type.Pawn);

            pieceImages[from.Row, from.Column].Source = null;

            // Show promotion menu
            PromotionMenu promMenu = new PromotionMenu(gameState.Current_Player);
            MenuContainer.Content = promMenu;

            // Handle selected promotion piece
            promMenu.PieceSelected += type =>
            {
                MenuContainer.Content = null;

                Move promMove = new PawnPromotion(from, to, type);
                HandleMove(promMove);
            };
        }

        // Executes move and updates board
        private void HandleMove(Move move)
        {
            gameState.MakeMove(move);
            DrawBoard(gameState.Board);

            // Check if game ended
            if (gameState.IsGameOver())
            {
                ShowGameOver();
            }
        }

        // Caches moves for quick lookup on click
        private void CacheMoves(IEnumerable<Move> moves)
        {
            moveCache.Clear();

            foreach (Move move in moves)
            {
                moveCache[move.ToPos] = move;
            }
        }

        // Highlights possible moves
        private void ShowHighlights()
        {
            Color color = Color.FromArgb(150, 125, 255, 125);

            foreach (Position to in moveCache.Keys)
            {
                highlights[to.Row, to.Column].Fill = new SolidColorBrush(color);
            }
        }

        // Clears highlights
        private void HideHighlights()
        {
            foreach (Position to in moveCache.Keys)
            {
                highlights[to.Row, to.Column].Fill = Brushes.Transparent;
            }
        }

        // Checks if any menu is currently displayed
        private bool IsMenuOnScreen()
        {
            return MenuContainer.Content != null;
        }

        // Shows game over screen
        private void ShowGameOver()
        {
            GameOverMenu gameOverMenu = new GameOverMenu(gameState);
            MenuContainer.Content = gameOverMenu;

            // Handle restart or exit
            gameOverMenu.OptionSelect += option =>
            {
                if (option == Option.Restart)
                {
                    MenuContainer.Content = null;
                    RestartGame();
                }
                else
                {
                    Application.Current.Shutdown();
                }
            };
        }

        // Resets the game to initial state
        private void RestartGame()
        {
            selectedPos = null;
            HideHighlights();
            moveCache.Clear();
            selectedPos = null;

            gameState = new GameState(Board.Initial(), Player.White);
            DrawBoard(gameState.Board);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (!IsMenuOnScreen() && e.Key == Key.Escape)
            {
                ShowPauseRestartMenu();
            }
        }
        private void ShowPauseRestartMenu()
        {
            PauseRestartMenu pauseMenu = new PauseRestartMenu();
            MenuContainer.Content = pauseMenu;

            pauseMenu.OptionSelected += option =>
            {
                MenuContainer.Content = null;

                if (option == Option.Restart)
                {
                    RestartGame();
                }
            };
        }
    }
}