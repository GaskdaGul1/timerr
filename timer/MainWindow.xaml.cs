using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace timer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Timer variables
        private DispatcherTimer? _timer;
        private int _timeRemaining;
        private int _totalTime;
        private readonly System.Diagnostics.Stopwatch _stopwatch;

        private bool _isPaused;

        public MainWindow()
        {
            InitializeComponent();
            _stopwatch = new System.Diagnostics.Stopwatch();

            // Event handlers for buttons
            StartButton.Click += StartButton_Click;
            PauseButton.Click += PauseButton_Click;
            StopButton.Click += StopButton_Click;
            RepeatButton.Click += RepeatButton_Click;
            CalculateButton.Click += CalculateButton_Click;
            ClearButton.Click += ClearButton_Click;
        }

        // --- Timer Logic ---

        /// <summary>
        /// Handles the click event of the Start button.
        /// </summary>
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartTimer();
        }

                /// <summary>
        /// Starts the timer.
        /// </summary>
        private void StartTimer()
        {
            InlineTimeInput.Visibility = System.Windows.Visibility.Collapsed;
            TimerTextBlock.Visibility = System.Windows.Visibility.Visible;

            if (ParseTime(InlineTimeInput.Text, out int totalSeconds) && totalSeconds > 0)
            {
                _totalTime = totalSeconds;
                _timeRemaining = totalSeconds;

                if (_timer != null) _timer.Stop();

                _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) }; // ~60fps
                _timer.Tick += Timer_Tick;
                _timer.Start();

                _stopwatch.Restart();

                UpdateTimeDisplay();
                UpdateTimerVisuals();
            }
            else
            {
                MessageBox.Show("Please enter a valid time. You can use formats like HH:MM:SS, MM:SS, or just seconds.");
            }
        }
        /// <summary>
        /// Parses a time string (e.g., HH:MM:SS, MM:SS, or S) into total seconds.
        /// </summary>
        private bool ParseTime(string input, out int totalSeconds)
        {
            totalSeconds = 0;
            var parts = input.Split(':');
            try
            {
                if (parts.Length == 1)
                {
                    totalSeconds = int.Parse(parts[0]);
                }
                else if (parts.Length == 2)
                {
                    totalSeconds = int.Parse(parts[0]) * 60 + int.Parse(parts[1]);
                }
                else if (parts.Length == 3)
                {
                    totalSeconds = int.Parse(parts[0]) * 3600 + int.Parse(parts[1]) * 60 + int.Parse(parts[2]);
                }
                else
                {
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Handles the Tick event of the timer.
        /// </summary>
        private void Timer_Tick(object? sender, EventArgs e)
        {
            double elapsedSeconds = _stopwatch.Elapsed.TotalSeconds;
            double remainingSeconds = _totalTime - elapsedSeconds;

            if (remainingSeconds <= 0)
            {
                if (_timer != null) _timer.Stop();
                _stopwatch.Stop();
                _timeRemaining = 0;
                TimerTextBlock.Text = "Done!";
                // Set final state
                ProgressCircle.StrokeDashArray = new DoubleCollection { 0, ProgressCircle.ActualWidth * Math.PI };
                ProgressCircle.Stroke = Brushes.Red;
            }
            else
            {
                _timeRemaining = (int)Math.Ceiling(remainingSeconds);
                UpdateTimerVisuals();
            }
            UpdateTimeDisplay();
        }
        
                // --- UI Update Logic ---
        
                /// <summary>
                /// Updates the time display, showing hours if necessary.
                /// </summary>
                private void UpdateTimeDisplay()
                {
                    TimeSpan timeSpan = TimeSpan.FromSeconds(_timeRemaining);
                    // Show hours only if the total time was an hour or more
                    if (_totalTime >= 3600)
                    {
                        TimerTextBlock.Text = string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
                    }
                    else
                    { 
                        TimerTextBlock.Text = string.Format("{0:D2}:{1:D2}", timeSpan.Minutes, timeSpan.Seconds);
                    }
                }
        
                        /// <summary>
                        /// Updates the timer visuals, including the progress circle and color.
                        /// </summary>
                        private void UpdateTimerVisuals()
                        {
                            double elapsedSeconds = _stopwatch.Elapsed.TotalSeconds;
                            double percentageRemaining = (_totalTime > 0) ? 1.0 - (elapsedSeconds / _totalTime) : 0.0;
                            percentageRemaining = Math.Clamp(percentageRemaining, 0.0, 1.0);
                
                            // Update Animation to "drain" the circle
                            if (ProgressCircle.ActualWidth == 0) return;
                            double circumference = ProgressCircle.ActualWidth * Math.PI;
                            if (circumference <= 0) return;
                
                            double dashLength = circumference * percentageRemaining;
                            ProgressCircle.StrokeDashArray = new DoubleCollection { dashLength, circumference };
                            ProgressCircle.StrokeDashOffset = 0;
                
                            // Update Color based on remaining time
                            byte r, g, b = 0;
                
                            if (percentageRemaining > 0.5)
                            {
                                // Green to Orange transition (100% to 50%)
                                r = (byte)(255 * (1 - (percentageRemaining - 0.5) * 2));
                                g = 255;
                            }
                            else
                            {
                                // Orange to Red transition (50% to 0%)
                                r = 255;
                                g = (byte)(255 * (percentageRemaining * 2));
                            }
                
                            ProgressCircle.Stroke = new SolidColorBrush(Color.FromRgb(r, g, b));
                        }                
        
        /// <summary>
        /// Handles the MouseLeftButtonUp event of the TimerDisplay.
        /// </summary>
        private void TimerDisplay_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Prevent editing if a timer is running or paused
            if (_totalTime > 0) return;

            TimerTextBlock.Visibility = System.Windows.Visibility.Collapsed;
            InlineTimeInput.Visibility = System.Windows.Visibility.Visible;
            InlineTimeInput.Text = TimerTextBlock.Text;
            InlineTimeInput.Focus();
            if (this.Resources["BlinkAnimation"] is Storyboard storyboard)
            {
                storyboard.Begin();
            }
        }

        /// <summary>
        /// Handles the LostFocus event of the InlineTimeInput.
        /// </summary>
        private void InlineTimeInput_LostFocus(object sender, RoutedEventArgs e)
        {
            InlineTimeInput.Visibility = System.Windows.Visibility.Collapsed;
            TimerTextBlock.Visibility = System.Windows.Visibility.Visible;

            string[] parts = InlineTimeInput.Text.Split(':');
            bool corrected = false;
            for (int i = 0; i < parts.Length; i++)
            {
                if (int.TryParse(parts[i], out int val))
                {
                    if (i > 0 && val > 59) // 0 is hours, 1 is minutes, 2 is seconds
                    {
                        parts[i] = "59";
                        corrected = true;
                    }
                }
            }

            if (corrected)
            {
                InlineTimeInput.Text = string.Join(":", parts);
                MessageBox.Show("Minutes and seconds cannot be greater than 59. The values have been adjusted.", "Invalid Time", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            if (ParseTime(InlineTimeInput.Text, out int totalSeconds) && totalSeconds > 0)
            {
                TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);
                if (totalSeconds >= 3600)
                {
                    TimerTextBlock.Text = string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
                }
                else
                {
                    TimerTextBlock.Text = string.Format("{0:D2}:{1:D2}", timeSpan.Minutes, timeSpan.Seconds);
                }
            }
        }

        /// <summary>
        /// Handles the KeyDown event of the InlineTimeInput.
        /// </summary>
        private void InlineTimeInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                StartTimer();
            }
        }

        /// <summary>
        /// Handles the click event of the Repeat button.
        /// </summary>
        private void RepeatButton_Click(object sender, RoutedEventArgs e)
        {
            if (_totalTime > 0)
            {
                _timeRemaining = _totalTime;
                if (_timer == null)
                {
                    _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                    _timer.Tick += Timer_Tick;
                }
                _timer.Start();
                _isPaused = false;
                var path = PauseButton.Content as Path;
                if (path != null)
                {
                    path.Data = Geometry.Parse("M176 64h-32c-17.673 0-32 14.327-32 32v320c0 17.673 14.327 32 32 32h32c17.673 0 32-14.327 32-32V96c0-17.673-14.327-32-32-32zm192 0h-32c-17.673 0-32 14.327-32 32v320c0 17.673 14.327 32 32 32h32c17.673 0 32-14.327 32-32V96c0-17.673-14.327-32-32-32z");
                }
            }
        }

                /// <summary>
        /// Handles the click event of the Stop button.
        /// </summary>
        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            if (_timer != null) _timer.Stop();
            _stopwatch.Reset();
            _timeRemaining = 0;
            _totalTime = 0;
            _isPaused = false; // Reset paused state
            UpdateTimeDisplay();
            UpdateTimerVisuals(); // Reset visuals to full green circle

            // Reset pause button icon
            var path = PauseButton.Content as Path;
            if (path != null)
            {
                path.Data = Geometry.Parse("M176 64h-32c-17.673 0-32 14.327-32 32v320c0 17.673 14.327 32 32 32h32c17.673 0 32-14.327 32-32V96c0-17.673-14.327-32-32-32zm192 0h-32c-17.673 0-32 14.327-32 32v320c0 17.673 14.327 32 32 32h32c17.673 0 32-14.327 32-32V96c0-17.673-14.327-32-32-32z");
            }
        }

        /// <summary>
        /// Handles the click event of the Pause button.
        /// </summary>
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (_timer == null) return;

            var path = PauseButton.Content as Path;
            if (path == null) return;

            if (_isPaused)
            {
                _timer.Start();
                _stopwatch.Start();
                _isPaused = false;
                path.Data = Geometry.Parse("M176 64h-32c-17.673 0-32 14.327-32 32v320c0 17.673 14.327 32 32 32h32c17.673 0 32-14.327 32-32V96c0-17.673-14.327-32-32-32zm192 0h-32c-17.673 0-32 14.327-32 32v320c0 17.673 14.327 32 32 32h32c17.673 0 32-14.327 32-32V96c0-17.673-14.327-32-32-32z");
            }
            else
            {
                _timer.Stop();
                _stopwatch.Stop();
                _isPaused = true;
                path.Data = Geometry.Parse("M128 96v320l256-160z");
            }
        }
        // --- Student Attendance Logic ---

        /// <summary>
        /// Handles the click event of the Clear button.
        /// </summary>
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            TotalStudentsTextBox.Text = "0";
            PresentStudentsTextBox.Text = "0";
            PercentageTextBlock.Text = "0%";
            AttendanceCircle.Stroke = Brushes.Gray;
        }

        /// <summary>
        /// Handles the click event of the Calculate button.
        /// </summary>
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TotalStudentsTextBox.Text, out int total) && int.TryParse(PresentStudentsTextBox.Text, out int present))
            {
                if (total > 0 && present >= 0 && present <= total)
                {
                    double percentageValue = (double)present / total;
                    PercentageTextBlock.Text = string.Format("{0:P0}", percentageValue);
                    UpdateAttendanceColor(percentageValue);
                }
                else
                {
                    PercentageTextBlock.Text = "Error";
                    AttendanceCircle.Stroke = Brushes.Gray;
                }
            }
            else
            {
                MessageBox.Show("Please enter valid numbers for the students.");
            }
        }

        /// <summary>
        /// Updates the color of the attendance circle based on the percentage.
        /// </summary>
        private void UpdateAttendanceColor(double percentage)
        {
            byte r, g;
            if (percentage < 0.5) { r = 255; g = (byte)(255 * (percentage * 2)); }
            else { g = 255; r = (byte)(255 * (1.0 - (percentage - 0.5) * 2)); }
            AttendanceCircle.Stroke = new SolidColorBrush(Color.FromRgb(r, g, 0));
        }

        /// <summary>
        /// Validates that the text input is numeric.
        /// </summary>
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextNumeric(e.Text);
        }

        /// <summary>
        /// Checks if a string is numeric.
        /// </summary>
        private static bool IsTextNumeric(string str)
        {
            return str.All(char.IsDigit);
        }

        /// <summary>
        /// Handles the PreviewKeyDown event of the InlineTimeInput.
        /// </summary>
        private void InlineTimeInput_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (e.Key == Key.Back)
                {
                    // Prevent deleting the colons
                    if (textBox.CaretIndex == 3 || textBox.CaretIndex == 6)
                    {
                        e.Handled = true;
                    }
                }
                else if (e.Key == Key.Delete)
                {
                    // Prevent deleting the colons
                    if (textBox.CaretIndex == 2 || textBox.CaretIndex == 5)
                    {
                        e.Handled = true;
                    }
                }
            }
        }
    }
}
