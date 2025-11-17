using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System;

namespace GISDesktopApp.Views
{
    /// <summary>
    /// Interaction logic for InputView.xaml
    /// </summary>
    public partial class InputView : UserControl
    {
        // 1. CORRECTED: Declared as a standard C# event (required by MainWindow.xaml.cs)
        //    The '?' makes it nullable to satisfy CS8618 warnings in modern .NET.
        public event EventHandler<string>? VideoSelected;

        // Corrected: Used 'string?' to allow null, satisfying CS8618
        public string? SelectedVideoPath { get; private set; }

        public InputView()
        {
            InitializeComponent();
        }

        // Helper method to raise the event
        private void OnVideoSelected(string filePath)
        {
            // The '?' safely invokes the event only if it has subscribers
            VideoSelected?.Invoke(this, filePath);
        }

        // 2. CORRECTED: The method for the Browse button click event
        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Video Files|*.mp4;*.avi;*.mov";
            if (openFile.ShowDialog() == true)
            {
                SelectedVideoPath = openFile.FileName;

                // You'll need to update the FileNameText TextBlock in XAML here, 
                // but for now, we focus on navigation logic:
                // FileNameText.Text = $"Selected: {System.IO.Path.GetFileName(SelectedVideoPath)}";

                // Trigger the event to tell MainWindow to switch pages
                OnVideoSelected(SelectedVideoPath);
            }
        }

        // 3. CORRECTED: The method for the Drag & Drop (Drop) event
        private void VideoDrop_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                {
                    SelectedVideoPath = files[0];
                    // FileNameText.Text = $"Selected: {System.IO.Path.GetFileName(SelectedVideoPath)}";

                    OnVideoSelected(SelectedVideoPath);
                }
            }
        }

        // 4. CORRECTED: The method for the Drag & Drop (DragOver) event
        private void VideoDrop_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
    }
}