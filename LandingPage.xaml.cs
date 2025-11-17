using System.Windows;

namespace GISDesktopApp
{
    // The class name must match the x:Class in your XAML file.
    public partial class LandingPage : Window
    {
        public LandingPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the click event for the "Start Video Processing" button.
        /// </summary>
        private void StartProcessing_Click(object sender, RoutedEventArgs e)
        {
            // 1. Create an instance of your existing main application window.
            //    (Make sure your main window's class name is 'MainWindow')
            MainWindow uploadWindow = new MainWindow();

            // 2. Display the main application window.
            uploadWindow.Show();

            // 3. Close the current landing page window so it's removed from memory.
            this.Close();
        }
    }
}