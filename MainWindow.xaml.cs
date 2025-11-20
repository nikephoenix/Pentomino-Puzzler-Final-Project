// Bradley's Lloyd Pentomino Puzzler Final Project For MSSA CAD

using System.Windows;

namespace Pentomino_Puzzler_Final_Project
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            var puzzleWindow = new PuzzleWindow();
            puzzleWindow.Show();
            this.Close();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}