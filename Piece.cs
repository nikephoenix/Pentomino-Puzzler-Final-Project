using System.Collections.Generic;
using System.Windows.Media;

namespace Pentomino_Puzzler_Final_Project
{
    /// <summary>
    /// Represents a Pentomino piece made of 5 blocks on a grid.
    /// Uses GridOffset positions relative to an origin cell.
    /// </summary>
    public class Piece
    {
        public string Name { get; }
        public List<GridOffset> Blocks { get; private set; } = new List<GridOffset>();
        public Brush Brush { get; }

        public Piece(string name, IEnumerable<GridOffset> blocks, Brush brush)
        {
            Name = name;
            Blocks.AddRange(blocks);
            Brush = brush;
        }

        /// <summary>
        /// Rotates the piece 90 degrees clockwise around (0,0).
        /// (x, y) -> (y, -x)
        /// </summary>
        public void RotateClockwise()
        {
            for (int i = 0; i < Blocks.Count; i++)
            {
                var p = Blocks[i];
                Blocks[i] = new GridOffset(p.Y, -p.X);
            }
        }

        /// <summary>
        /// Flips the piece horizontally around (0,0).
        /// (x, y) -> (-x, y)
        /// </summary>
        public void FlipHorizontal()
        {
            for (int i = 0; i < Blocks.Count; i++)
            {
                var p = Blocks[i];
                Blocks[i] = new GridOffset(-p.X, p.Y);
            }
        }
    }
}