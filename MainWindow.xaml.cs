using System.Windows;
using GISDesktopApp.Views;
using System;

namespace GISDesktopApp
{
    public partial class MainWindow : Window
    {
        private InputView inputView;
        private OutputView outputView;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize the views
            inputView = new InputView();
            outputView = new OutputView();

            // Subscribe to the event raised when a video is selected
            inputView.VideoSelected += InputView_VideoSelected;

            // Show the starting page
            ShowInputView();
        }

        // Event handler: Fired when the user selects a video in InputView
        private void InputView_VideoSelected(object sender, string videoPath)
        {
            UpdateStatus($"File selected. Starting processing: {System.IO.Path.GetFileName(videoPath)}");

            // --- Placeholder for actual processing logic ---

            // Dummy data to allow the OutputView to load without errors
            var dummyCoordinates = new System.Collections.Generic.List<object>();

            // Switch to the Output Page
            ShowOutputView(
                dummyCoordinates,
                "path/to/placeholder_image.png"
            );
        }

        private void ShowInputView()
        {
            MainContentArea.Content = inputView;
            StatusText.Text = "Ready for video upload.";
        }

        public void ShowOutputView(object coordinateData, string imagePath)
        {
            // Load the data into the OutputView instance
            outputView.LoadData(coordinateData, imagePath);

            // Switch the content displayed in the MainContentArea
            MainContentArea.Content = outputView;
            StatusText.Text = "Processing complete. Results are available.";
        }

        public void UpdateStatus(string message)
        {
            StatusText.Text = message;
        }
    }
}