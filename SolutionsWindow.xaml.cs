using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Pentomino_Puzzler_Final_Project
{
    public partial class SolutionsWindow : Window
    {
        private const int Columns = 10;   // 10 wide
        private const int Rows = 6;       // 6 high
        private const int CellSize = 30;

        // solutions[solutionIndex, row, col]
        private readonly char[,,] _solutions = new char[5, Rows, Columns];

        // map from piece letter -> brush
        private Dictionary<char, Brush> _pieceColors;

        public SolutionsWindow()
        {
            InitializeComponent();

            // 6 rows of 10 chars each – Solution 1 (from a known 6x10 pentomino tiling)
            string[] sol1Rows =
            {
                "UURTTTQQQQ",
                "URRRTVVVSQ",
                "UUXRTVZZSY",
                "PXXXWVZSSY",
                "PPXWWZZSYY",
                "PPWWOOOOOY"
            };

            // Solution 2 – another valid tiling with different layout
            string[] sol2Rows =
            {
                "OWSSQQQQPP",
                "OWWSSSRQPP",
                "OTWWRRRUUP",
                "OTTTXRZZUV",
                "OTYXXXZUUV",
                "YYYYXZZVVV"
            };

            // Fill base solutions
            SetSolutionFromRows(0, sol1Rows);
            SetSolutionFromRows(1, sol2Rows);

            // Solution 3 = rotate solution 1 by 180°
            SetSolutionRot180(2, 0);

            // Solution 4 = rotate solution 2 by 180°
            SetSolutionRot180(3, 1);

            // Solution 5 = mirror solution 1 horizontally
            SetSolutionMirrorHorizontal(4, 0);

            // Build color map based on letters used across all solutions
            InitPieceColors();

            // Draw all 5 solution canvases
            DrawSolutionGrid(canvasSol1, 0);
            DrawSolutionGrid(canvasSol2, 1);
            DrawSolutionGrid(canvasSol3, 2);
            DrawSolutionGrid(canvasSol4, 3);
            DrawSolutionGrid(canvasSol5, 4);
        }

        /// <summary>
        /// Copies a 6x10 solution from 6 strings of length 10
        /// into the _solutions array at the given index.
        /// </summary>
        private void SetSolutionFromRows(int solutionIndex, string[] rows)
        {
            if (rows.Length != Rows)
                throw new ArgumentException("Each solution must have 6 rows.");

            for (int y = 0; y < Rows; y++)
            {
                if (rows[y].Length != Columns)
                    throw new ArgumentException("Each row must have 10 characters.");

                for (int x = 0; x < Columns; x++)
                {
                    _solutions[solutionIndex, y, x] = rows[y][x];
                }
            }
        }

        /// <summary>
        /// Creates solution dstIndex as a 180-degree rotation of solution srcIndex.
        /// </summary>
        private void SetSolutionRot180(int dstIndex, int srcIndex)
        {
            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                {
                    int srcX = Columns - 1 - x; // 9 - x
                    int srcY = Rows - 1 - y;    // 5 - y
                    _solutions[dstIndex, y, x] = _solutions[srcIndex, srcY, srcX];
                }
            }
        }

        /// <summary>
        /// Creates solution dstIndex as a horizontal mirror of solution srcIndex.
        /// </summary>
        private void SetSolutionMirrorHorizontal(int dstIndex, int srcIndex)
        {
            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                {
                    int srcX = Columns - 1 - x;
                    _solutions[dstIndex, y, x] = _solutions[srcIndex, y, srcX];
                }
            }
        }

        /// <summary>
        /// Builds a dictionary mapping each distinct letter across all
        /// solutions to a consistent Brush (color).
        /// </summary>
        private void InitPieceColors()
        {
            var set = new HashSet<char>();

            for (int s = 0; s < 5; s++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    for (int x = 0; x < Columns; x++)
                    {
                        char ch = _solutions[s, y, x];
                        if (ch != ' ' && ch != '\0')
                            set.Add(ch);
                    }
                }
            }

            // You can choose any color palette; here are 12 distinct ones:
            Brush[] palette =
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

            var letters = set.OrderBy(c => c).ToList(); // stable order for reproducibility
            _pieceColors = new Dictionary<char, Brush>();

            for (int i = 0; i < letters.Count; i++)
            {
                _pieceColors[letters[i]] = palette[i % palette.Length];
            }
        }

        /// <summary>
        /// Draws a 6 x 10 rectangle with color-coded pieces for the given solution index.
        /// Each distinct letter is a piece, rendered as a solid colored region.
        /// </summary>
        private void DrawSolutionGrid(System.Windows.Controls.Canvas canvas, int solutionIndex)
        {
            if (canvas == null)
                return;

            canvas.Width = Columns * CellSize;
            canvas.Height = Rows * CellSize;
            canvas.Children.Clear();

            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                {
                    char ch = _solutions[solutionIndex, y, x];

                    Brush fill = Brushes.LightGray;
                    if (_pieceColors.TryGetValue(ch, out var pieceBrush))
                    {
                        fill = pieceBrush;
                    }

                    var rect = new Rectangle
                    {
                        Width = CellSize,
                        Height = CellSize,
                        Fill = fill,
                        Stroke = Brushes.Black,
                        StrokeThickness = 0.5
                    };

                    Canvas.SetLeft(rect, x * CellSize);
                    Canvas.SetTop(rect, y * CellSize);
                    canvas.Children.Add(rect);
                }
            }
        }
    }
}