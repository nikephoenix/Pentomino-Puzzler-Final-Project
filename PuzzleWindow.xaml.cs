using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Pentomino_Puzzler_Final_Project
{
    public partial class PuzzleWindow : Window
    {
        private Board _board;
        private List<Piece> _pieces;
        private Piece _currentPiece;
        private int _cellSize = 40;

        // Track where each piece is placed on the board
        private int[] _pieceOriginX;
        private int[] _pieceOriginY;

        // Last origin used for the current piece
        private int _currentOriginX;
        private int _currentOriginY;

        private Button _selectedPieceButton;

        // Hover ghost state
        private int _hoverX;
        private int _hoverY;
        private bool _hasHover;

        // Timer / best time
        private Stopwatch _stopwatch;
        private HighScore _highScore;

        public PuzzleWindow()
        {
            InitializeComponent();

            _board = new Board(10, 6);  // 10 columns x 6 rows
            _pieces = CreateAllPentominoPieces();
            _currentPiece = _pieces[0];

            _pieceOriginX = new int[_pieces.Count];
            _pieceOriginY = new int[_pieces.Count];
            for (int i = 0; i < _pieces.Count; i++)
            {
                _pieceOriginX[i] = -1;
                _pieceOriginY[i] = -1;
            }

            _stopwatch = new Stopwatch();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            BoardCanvas.Width = _board.Columns * _cellSize;
            BoardCanvas.Height = _board.Rows * _cellSize;

            LoadHighScore();
            UpdateBestTimeText();

            BuildPieceSelectionButtons();

            this.Focusable = true;
            this.Focus();

            _stopwatch.Restart();
            DrawBoard();
        }

        #region High Score / DB

        private void LoadHighScore()
        {
            try
            {
                using (var db = new ScoresContext())
                {
                    db.Database.EnsureCreated();
                    _highScore = db.HighScores.FirstOrDefault();
                    if (_highScore == null)
                    {
                        _highScore = new HighScore { BestTimeSeconds = 0 };
                        db.HighScores.Add(_highScore);
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading high score: " + ex.Message,
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                _highScore = new HighScore { BestTimeSeconds = 0 };
            }
        }

        private void SaveHighScoreIfBetter(double seconds)
        {
            try
            {
                using (var db = new ScoresContext())
                {
                    db.Database.EnsureCreated();

                    var hs = db.HighScores.FirstOrDefault();
                    if (hs == null)
                    {
                        hs = new HighScore { BestTimeSeconds = seconds };
                        db.HighScores.Add(hs);
                    }
                    else if (hs.BestTimeSeconds <= 0 || seconds < hs.BestTimeSeconds)
                    {
                        hs.BestTimeSeconds = seconds;
                        db.HighScores.Update(hs);
                    }

                    db.SaveChanges();
                    _highScore = hs;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving high score: " + ex.Message,
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void UpdateBestTimeText()
        {
            if (_highScore == null || _highScore.BestTimeSeconds <= 0)
                txtBestTime.Text = "Best time: --";
            else
                txtBestTime.Text = $"Best time: {_highScore.BestTimeSeconds:F1} s";
        }

        #endregion

        #region Piece Setup

        private List<Piece> CreateAllPentominoPieces()
        {
            var list = new List<Piece>();

            Brush[] colors =
            {
                Brushes.SteelBlue,
                Brushes.OrangeRed,
                Brushes.ForestGreen,
                Brushes.MediumPurple,
                Brushes.Goldenrod,
                Brushes.CadetBlue,
                Brushes.IndianRed,
                Brushes.DarkKhaki,
                Brushes.MediumSeaGreen,
                Brushes.SaddleBrown,
                Brushes.DarkMagenta,
                Brushes.DarkCyan
            };

            int c = 0;

            // F
            list.Add(new Piece("F",
                new[]
                {
                    new GridOffset(1, 0),
                    new GridOffset(0, 1),
                    new GridOffset(1, 1),
                    new GridOffset(1, 2),
                    new GridOffset(2, 2)
                }, colors[c++]));

            // I
            list.Add(new Piece("I",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(0, 1),
                    new GridOffset(0, 2),
                    new GridOffset(0, 3),
                    new GridOffset(0, 4)
                }, colors[c++]));

            // L
            list.Add(new Piece("L",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(0, 1),
                    new GridOffset(0, 2),
                    new GridOffset(0, 3),
                    new GridOffset(1, 3)
                }, colors[c++]));

            // P
            list.Add(new Piece("P",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(1, 0),
                    new GridOffset(0, 1),
                    new GridOffset(1, 1),
                    new GridOffset(0, 2)
                }, colors[c++]));

            // N
            list.Add(new Piece("N",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(0, 1),
                    new GridOffset(1, 1),
                    new GridOffset(1, 2),
                    new GridOffset(1, 3)
                }, colors[c++]));

            // T
            list.Add(new Piece("T",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(1, 0),
                    new GridOffset(2, 0),
                    new GridOffset(1, 1),
                    new GridOffset(1, 2)
                }, colors[c++]));

            // U
            list.Add(new Piece("U",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(2, 0),
                    new GridOffset(0, 1),
                    new GridOffset(1, 1),
                    new GridOffset(2, 1)
                }, colors[c++]));

            // V
            list.Add(new Piece("V",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(0, 1),
                    new GridOffset(0, 2),
                    new GridOffset(1, 2),
                    new GridOffset(2, 2)
                }, colors[c++]));

            // W
            list.Add(new Piece("W",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(0, 1),
                    new GridOffset(1, 1),
                    new GridOffset(1, 2),
                    new GridOffset(2, 2)
                }, colors[c++]));

            // X
            list.Add(new Piece("X",
                new[]
                {
                    new GridOffset(1, 0),
                    new GridOffset(0, 1),
                    new GridOffset(1, 1),
                    new GridOffset(2, 1),
                    new GridOffset(1, 2)
                }, colors[c++]));

            // Y
            list.Add(new Piece("Y",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(0, 1),
                    new GridOffset(0, 2),
                    new GridOffset(0, 3),
                    new GridOffset(1, 1)
                }, colors[c++]));

            // Z
            list.Add(new Piece("Z",
                new[]
                {
                    new GridOffset(0, 0),
                    new GridOffset(1, 0),
                    new GridOffset(1, 1),
                    new GridOffset(1, 2),
                    new GridOffset(2, 2)
                }, colors[c++]));

            return list;
        }

        private void BuildPieceSelectionButtons()
        {
            PiecePanel.Children.Clear();
            _selectedPieceButton = null;

            foreach (var piece in _pieces)
            {
                var btn = new Button
                {
                    Margin = new Thickness(4),
                    Padding = new Thickness(4),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Tag = piece
                };
                btn.Click += PieceButton_Click;

                var stack = new StackPanel
                {
                    Orientation = Orientation.Vertical,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                var txt = new TextBlock
                {
                    Text = piece.Name,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 2)
                };

                var previewCanvas = new Canvas
                {
                    Background = Brushes.White,
                    Margin = new Thickness(2)
                };

                DrawPiecePreview(piece, previewCanvas);

                stack.Children.Add(txt);
                stack.Children.Add(previewCanvas);

                btn.Content = stack;
                PiecePanel.Children.Add(btn);
            }
        }

        private void DrawPiecePreview(Piece piece, Canvas canvas)
        {
            if (piece.Blocks == null || piece.Blocks.Count == 0)
                return;

            int minX = piece.Blocks.Min(b => b.X);
            int maxX = piece.Blocks.Max(b => b.X);
            int minY = piece.Blocks.Min(b => b.Y);
            int maxY = piece.Blocks.Max(b => b.Y);

            int widthBlocks = maxX - minX + 1;
            int heightBlocks = maxY - minY + 1;

            int previewCell = 12;

            canvas.Width = widthBlocks * previewCell + 2;
            canvas.Height = heightBlocks * previewCell + 2;
            canvas.Children.Clear();

            foreach (var block in piece.Blocks)
            {
                int nx = block.X - minX;
                int ny = block.Y - minY;

                var rect = new Rectangle
                {
                    Width = previewCell,
                    Height = previewCell,
                    Fill = piece.Brush,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1
                };

                Canvas.SetLeft(rect, nx * previewCell);
                Canvas.SetTop(rect, ny * previewCell);
                canvas.Children.Add(rect);
            }
        }

        #endregion

        #region Drawing / Input

        private void DrawBoard()
        {
            BoardCanvas.Children.Clear();

            // Draw grid + placed cells
            for (int x = 0; x < _board.Columns; x++)
            {
                for (int y = 0; y < _board.Rows; y++)
                {
                    var cellRect = new Rectangle
                    {
                        Width = _cellSize,
                        Height = _cellSize,
                        Stroke = Brushes.Gray,
                        StrokeThickness = 1
                    };
                    Canvas.SetLeft(cellRect, x * _cellSize);
                    Canvas.SetTop(cellRect, y * _cellSize);
                    BoardCanvas.Children.Add(cellRect);

                    int pid = _board.Cells[x, y];
                    if (pid != 0)
                    {
                        var piece = _pieces[pid - 1];
                        var fillRect = new Rectangle
                        {
                            Width = _cellSize,
                            Height = _cellSize,
                            Fill = piece.Brush,
                            Stroke = Brushes.Black,
                            StrokeThickness = 1
                        };
                        Canvas.SetLeft(fillRect, x * _cellSize);
                        Canvas.SetTop(fillRect, y * _cellSize);
                        BoardCanvas.Children.Add(fillRect);
                    }
                }
            }

            // Hover ghost preview for the currently selected piece
            if (_currentPiece != null && _hasHover)
            {
                int originX = _hoverX;
                int originY = _hoverY;
                int pieceId = _pieces.IndexOf(_currentPiece) + 1;

                bool canPreview = _board.CanPlaceOrMovePiece(_currentPiece, originX, originY, pieceId);

                if (canPreview)
                {
                    foreach (var block in _currentPiece.Blocks)
                    {
                        int gx = originX + block.X;
                        int gy = originY + block.Y;

                        var rect = new Rectangle
                        {
                            Width = _cellSize,
                            Height = _cellSize,
                            Fill = _currentPiece.Brush,
                            Stroke = Brushes.Black,
                            StrokeThickness = 1,
                            Opacity = 0.6 // ghost look
                        };

                        Canvas.SetLeft(rect, gx * _cellSize);
                        Canvas.SetTop(rect, gy * _cellSize);
                        BoardCanvas.Children.Add(rect);
                    }
                }
            }
        }

        private void PieceButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Piece piece)
            {
                _currentPiece = piece;

                if (_selectedPieceButton != null)
                    _selectedPieceButton.Background = SystemColors.ControlBrush;

                _selectedPieceButton = btn;
                _selectedPieceButton.Background = Brushes.LightBlue;

                int pieceIndex = _pieces.IndexOf(_currentPiece);
                if (pieceIndex >= 0 && _pieceOriginX[pieceIndex] >= 0)
                {
                    _currentOriginX = _pieceOriginX[pieceIndex];
                    _currentOriginY = _pieceOriginY[pieceIndex];
                }
                else
                {
                    _currentOriginX = 0;
                    _currentOriginY = 0;
                }

                DrawBoard();
            }
        }

        private void BoardCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_currentPiece == null)
                return;

            var pos = e.GetPosition(BoardCanvas);
            int x = (int)(pos.X / _cellSize);
            int y = (int)(pos.Y / _cellSize);

            if (x != _hoverX || y != _hoverY)
            {
                _hoverX = x;
                _hoverY = y;
                _hasHover = true;
                DrawBoard();
            }
        }

        private void BoardCanvas_MouseLeave(object sender, MouseEventArgs e)
        {
            _hasHover = false;
            DrawBoard();
        }

        /// <summary>
        /// Left-click:
        /// - If clicking on an occupied cell: select that piece.
        /// - If clicking on empty cell: try to move/place current piece there.
        /// </summary>
        private void BoardCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Ensure arrow keys go to the board after clicking it
            BoardCanvas.Focus();

            var pos = e.GetPosition(BoardCanvas);
            int x = (int)(pos.X / _cellSize);
            int y = (int)(pos.Y / _cellSize);

            if (x < 0 || x >= _board.Columns || y < 0 || y >= _board.Rows)
                return;

            int cellPieceId = _board.Cells[x, y];

            if (cellPieceId != 0)
            {
                // Clicked on an existing piece → select that piece
                _currentPiece = _pieces[cellPieceId - 1];

                // Highlight matching button
                foreach (var child in PiecePanel.Children)
                {
                    if (child is Button b && b.Tag == _currentPiece)
                    {
                        if (_selectedPieceButton != null)
                            _selectedPieceButton.Background = SystemColors.ControlBrush;

                        _selectedPieceButton = b;
                        _selectedPieceButton.Background = Brushes.LightBlue;
                        break;
                    }
                }

                int idx = cellPieceId - 1;
                if (idx >= 0 && _pieceOriginX[idx] >= 0)
                {
                    _currentOriginX = _pieceOriginX[idx];
                    _currentOriginY = _pieceOriginY[idx];
                }
                else
                {
                    _currentOriginX = x;
                    _currentOriginY = y;
                }

                _hoverX = x;
                _hoverY = y;
                _hasHover = true;

                DrawBoard();
            }
            else
            {
                // Empty cell: try to move/place the current piece
                if (_currentPiece == null)
                    return;

                _hoverX = x;
                _hoverY = y;
                _hasHover = true;

                _currentOriginX = x;
                _currentOriginY = y;

                int pieceId = _pieces.IndexOf(_currentPiece) + 1;

                if (_board.CanPlaceOrMovePiece(_currentPiece, _currentOriginX, _currentOriginY, pieceId))
                {
                    _board.ClearPiece(pieceId);
                    _board.PlacePiece(_currentPiece, _currentOriginX, _currentOriginY, pieceId);

                    int idx = pieceId - 1;
                    _pieceOriginX[idx] = _currentOriginX;
                    _pieceOriginY[idx] = _currentOriginY;

                    DrawBoard();
                    CheckForWin();
                }
            }
        }

        /// <summary>
        /// Keyboard:
        /// R = rotate, F = flip
        /// Arrow keys = move current piece (1 cell each)
        /// </summary>
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (_currentPiece == null)
                return;

            if (e.Key == Key.R)
            {
                _currentPiece.RotateClockwise();

                // If it's on the tray, re-place with new shape
                MoveCurrentPieceBy(0, 0);

                _hasHover = false;
                DrawBoard();
            }
            else if (e.Key == Key.F)
            {
                _currentPiece.FlipHorizontal();

                MoveCurrentPieceBy(0, 0);

                _hasHover = false;
                DrawBoard();
            }
            else if (e.Key == Key.Left)
            {
                MoveCurrentPieceBy(-1, 0);
            }
            else if (e.Key == Key.Right)
            {
                MoveCurrentPieceBy(1, 0);
            }
            else if (e.Key == Key.Down)
            {
                MoveCurrentPieceBy(0, 1);
            }
            else if (e.Key == Key.Up)
            {
                MoveCurrentPieceBy(0, -1);
            }
        }

        /// <summary>
        /// Attempts to slide the current piece by (dx, dy) on the tray.
        /// Only moves if within bounds and no overlap.
        /// Also used with (0,0) after rotate/flip to refresh on the board.
        /// </summary>
        private void MoveCurrentPieceBy(int dx, int dy)
        {
            int pieceIndex = _pieces.IndexOf(_currentPiece);
            if (pieceIndex < 0)
                return;

            int pieceId = pieceIndex + 1;

            // Only allow movement if the piece has been placed at least once
            if (_pieceOriginX[pieceIndex] < 0 || _pieceOriginY[pieceIndex] < 0)
                return;

            int newOriginX = _pieceOriginX[pieceIndex] + dx;
            int newOriginY = _pieceOriginY[pieceIndex] + dy;

            if (_board.CanPlaceOrMovePiece(_currentPiece, newOriginX, newOriginY, pieceId))
            {
                _board.ClearPiece(pieceId);
                _board.PlacePiece(_currentPiece, newOriginX, newOriginY, pieceId);

                _pieceOriginX[pieceIndex] = newOriginX;
                _pieceOriginY[pieceIndex] = newOriginY;

                _currentOriginX = newOriginX;
                _currentOriginY = newOriginY;

                _hoverX = newOriginX;
                _hoverY = newOriginY;
                _hasHover = true;

                DrawBoard();
                CheckForWin();
            }
        }

        #endregion

        #region Win / Buttons

        private void CheckForWin()
        {
            if (_board.IsFull())
            {
                _stopwatch.Stop();
                double seconds = _stopwatch.Elapsed.TotalSeconds;

                SaveHighScoreIfBetter(seconds);
                UpdateBestTimeText();

                MessageBox.Show(
                    $"Congratulations! You solved the 6 x 10 pentomino tray.\n" +
                    $"Your time: {seconds:F1} seconds.\n" +
                    $"Best time: {_highScore.BestTimeSeconds:F1} seconds.",
                    "Puzzle Solved",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _stopwatch.Restart();
            }
        }

        private void btnHint_Click(object sender, RoutedEventArgs e)
        {
            string mnemonic =
                "One known 6 x 10 solution can be remembered with the mnemonic:\n\n" +
                "\"Big, little, men, found, tied, up, cross, mountain,\n" +
                " zebras, with seven crooked, stripes.\"\n\n" +
                "Use it as a hint about how the 12 pentomino pieces might be arranged.";
            MessageBox.Show(mnemonic, "Hint", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSolutions_Click(object sender, RoutedEventArgs e)
        {
            var win = new SolutionsWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            _board = new Board(10, 6);

            for (int i = 0; i < _pieces.Count; i++)
            {
                _pieceOriginX[i] = -1;
                _pieceOriginY[i] = -1;
            }

            _currentOriginX = 0;
            _currentOriginY = 0;
            _hasHover = false;
            _stopwatch.Restart();
            DrawBoard();
        }

        private void btnExitToMenu_Click(object sender, RoutedEventArgs e)
        {
            var menu = new MainWindow();
            menu.Show();
            this.Close();
        }

        #endregion
    }
}
