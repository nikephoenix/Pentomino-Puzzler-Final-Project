
namespace Pentomino_Puzzler_Final_Project
{
    /// <summary>
    /// Represents the puzzle board as a grid of cells.
    /// 0 = empty, >0 = occupied by a piece ID.
    /// </summary>
    public class Board
    {
        public int Columns { get; }
        public int Rows { get; }
        public int[,] Cells { get; }

        public Board(int columns, int rows)
        {
            Columns = columns;
            Rows = rows;
            Cells = new int[columns, rows];
        }

        /// <summary>
        /// Basic check: can this piece be placed at originX, originY
        /// if we treat any non-zero cell as blocked?
        /// </summary>
        public bool CanPlacePiece(Piece piece, int originX, int originY)
        {
            foreach (var block in piece.Blocks)
            {
                int x = originX + block.X;
                int y = originY + block.Y;

                // Out of bounds?
                if (x < 0 || x >= Columns || y < 0 || y >= Rows)
                    return false;

                // Already occupied?
                if (Cells[x, y] != 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Move-aware version: can we place this piece here if it may already
        /// be on the board as pieceId? Allows overlapping its own cells,
        /// but not other pieces.
        /// </summary>
        public bool CanPlaceOrMovePiece(Piece piece, int originX, int originY, int pieceId)
        {
            foreach (var block in piece.Blocks)
            {
                int x = originX + block.X;
                int y = originY + block.Y;

                // Out of bounds?
                if (x < 0 || x >= Columns || y < 0 || y >= Rows)
                    return false;

                int cell = Cells[x, y];

                // Allow empty or same piece; forbid other pieces
                if (cell != 0 && cell != pieceId)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Writes the piece ID into the Cells array at its block positions.
        /// Assumes a CanPlace* check was already done.
        /// </summary>
        public void PlacePiece(Piece piece, int originX, int originY, int pieceId)
        {
            foreach (var block in piece.Blocks)
            {
                int x = originX + block.X;
                int y = originY + block.Y;
                Cells[x, y] = pieceId;
            }
        }

        /// <summary>
        /// Clears any cells currently occupied by the given piece ID,
        /// so the piece can be moved to a new position.
        /// </summary>
        public void ClearPiece(int pieceId)
        {
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x, y] == pieceId)
                        Cells[x, y] = 0;
                }
            }
        }

        /// <summary>
        /// Returns true if all cells on the board are filled (non-zero).
        /// </summary>
        public bool IsFull()
        {
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x, y] == 0)
                        return false;
                }
            }
            return true;
        }
    }
}
