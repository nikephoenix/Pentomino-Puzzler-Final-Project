
namespace Pentomino_Puzzler_Final_Project
{
    /// <summary>
    /// Represents an (x, y) offset on the board grid.
    /// </summary>
    public struct GridOffset
    {
        public int X { get; set; }
        public int Y { get; set; }

        public GridOffset(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}