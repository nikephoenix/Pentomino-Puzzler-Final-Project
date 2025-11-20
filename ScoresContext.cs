using Microsoft.EntityFrameworkCore;

namespace Pentomino_Puzzler_Final_Project
{
    /// <summary>
    /// EF Core database context for saving best completion time in a local SQLite file.
    /// </summary>
    public class ScoresContext : DbContext
    {
        public DbSet<HighScore> HighScores { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // This creates/uses scores.db in the app folder
            optionsBuilder.UseSqlite("Data Source=scores.db");
        }
    }
}