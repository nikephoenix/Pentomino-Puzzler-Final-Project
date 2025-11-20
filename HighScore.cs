

namespace Pentomino_Puzzler_Final_Project
{
    /// <summary>
    /// Stores the best (fastest) completion time for the puzzle.
    /// </summary>
    public class HighScore
    {
        public int Id { get; set; }
        public double BestTimeSeconds { get; set; }
    }
}