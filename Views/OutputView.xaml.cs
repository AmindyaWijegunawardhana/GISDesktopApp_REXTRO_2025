using System.Windows;
using System.Windows.Controls;
using System.Collections;
using System.Windows.Media.Imaging; // For BitmapImage

namespace GISDesktopApp.Views
{
    public partial class OutputView : UserControl
    {
        public OutputView()
        {
            InitializeComponent();
        }

        // Method called by the MainWindow to populate the DataGrid and Image
        public void LoadData(object coordinateData, string imagePath)
        {
            // Set the DataGrid source safely
            if (coordinateData is IEnumerable enumerable)
            {
                CoordinatesDataGrid.ItemsSource = enumerable;
            }
            else
            {
                CoordinatesDataGrid.ItemsSource = null;
            }

            // Load image if path is valid
            if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
            {
                ModelPreviewImage.Source = new BitmapImage(new System.Uri(imagePath, System.UriKind.Absolute));
            }
            else
            {
                ModelPreviewImage.Source = null;
            }
        }

        private void DownloadCsv_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Exporting Coordinates to CSV... (Placeholder)");
        }

        private void Download3D_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Exporting 3D Model... (Placeholder)");
        }
    }
}