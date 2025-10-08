using System;
using System.Windows;

namespace timer
{
    public class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread] // This attribute is required for WPF applications
        public static void Main()
        {
            // Create a new instance of the WPF Application object
            var app = new Application();

            // Create the main window of our application
            var window = new MainWindow();

            // Run the application, showing the main window.
            // The application will automatically shut down when this window is closed.
            app.Run(window);
        }
    }
}