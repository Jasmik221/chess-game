using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ChessLogic;
// class responsible for main window of the application, handling user interactions and displaying the chess board
namespace SzachyUi
{
    
    public partial class MainWindow : Window
    {
        private readonly Image[,] pieceImages = new Image[8, 8];
        private readonly Rectangle[,] highlights = new Rectangle[8, 8];// cache for legal moves from the selected position, mapping destination positions to their corresponding moves
        private readonly Dictionary<Position, Move> moveCache = new Dictionary<Position, Move>();


        private GameState gameState;
        private Position selectedPos = null;

        public MainWindow()
        {
            InitializeComponent();
            InitializeBoard();
            gameState = new GameState(Board.Initial(), Player.White);
            DrawBoard(gameState.Board);
            


        }
        private void InitializeBoard()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Image pieceImage = new Image
                    {
                        Stretch = Stretch.Uniform
                    };

                    pieceImages[row, col] = pieceImage;
                    PieceGrid.Children.Add(pieceImage);// add piece image to the grid

                    Rectangle highlight = new Rectangle();// create highlight rectangle for legal move indication
                    highlights[row, col] = highlight;
                    HighlightGrid.Children.Add(highlight);
                }
            }
        }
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
        private void BoardGrid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point point =e.GetPosition(BoardGrid);
            Position pos = ToSquarePosition(point);

            if (selectedPos == null)
            {
                OnFromPositionSelected(pos);

            }
            else
            {
                OnToPositionSelected(pos);
            }
        }
        private Position ToSquarePosition(Point point)// convert mouse click coordinates to board position
        {
            double squareSize = BoardGrid.ActualWidth / 8;
            int row = (int)(point.Y / squareSize);
            int col = (int)(point.X / squareSize);
            return new Position(row, col);
        }
        private void OnFromPositionSelected( Position pos)// handle selection of piece to move, checking for legal moves and highlighting them
        {
            IEnumerable<Move> moves = gameState.LegalMovesForPiece(pos);

            if (moves.Any())
            {
                selectedPos = pos;
                CacheMoves(moves);
                ShowHighlights();
            }
        }

        private void OnToPositionSelected(Position pos)// handle selection of destination position and executing the move
        {
            selectedPos = null;
            HideHighlights();
            if(moveCache.TryGetValue(pos, out Move move))
            {
                HandleMove(move);
            }
        }

        private void HandleMove(Move move)// execute the move and update the board display
        {
            gameState.MakeMove(move);
            DrawBoard(gameState.Board);
        }
        private void CacheMoves(IEnumerable<Move> moves)// store legal moves in the cache for quick access when a destination position is selected
        {
            moveCache.Clear();
            foreach (Move move in moves)
            {
                moveCache[move.ToPos]= move;
            }
        }
        private void ShowHighlights()
        {
            Color color = Color.FromArgb(150, 125, 255, 125);
            foreach(Position to in moveCache.Keys)
            {
                highlights[to.Row, to.Column].Fill = new SolidColorBrush(color);
            } 
        }
        private void HideHighlights()
        {
            foreach(Position to in moveCache.Keys)
            {
                highlights[to.Row, to.Column].Fill = Brushes.Transparent;
            }

         }
    }
}