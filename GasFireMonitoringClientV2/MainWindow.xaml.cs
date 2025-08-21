using System.Windows;
using System.Windows.Threading;

namespace GasFireMonitoringClientV2
{
    /// <summary>
    /// Main window of the application
    /// This is what the user sees when the program runs
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer? _clockTimer;

        public MainWindow()
        {
            InitializeComponent();

            // Set up the window
            SetupWindow();

            // Start the clock in the status bar
            StartClock();
        }

        /// <summary>
        /// Set up initial window state
        /// </summary>
        private void SetupWindow()
        {
            // Update status
            StatusText.Text = "Application started - Ready to connect";

            // Set initial server status
            ServerStatusText.Text = "Server: Disconnected";
            LastUpdateText.Text = "Last Update: Never";

            // Set user info
            UserNameText.Text = "Not logged in";
        }

        /// <summary>
        /// Start the clock timer for the status bar
        /// </summary>
        private void StartClock()
        {
            _clockTimer = new DispatcherTimer();
            _clockTimer.Interval = TimeSpan.FromSeconds(1);
            _clockTimer.Tick += (sender, e) =>
            {
                TimeText.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            };
            _clockTimer.Start();

            // Set initial time
            TimeText.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// Handle login button click
        /// For now, just show a message - we'll add real login later
        /// </summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // For now, just show a simple message
                MessageBox.Show(
                    "Login functionality will be implemented in the next step!\n\n" +
                    "Server: atsdhala2.ddns.net\n" +
                    "This will connect to your Gas Fire Monitoring Server.",
                    "Login - Coming Soon",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Update status
                StatusText.Text = "Login clicked - Feature coming next";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Clean up when window closes
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            // Stop the timer
            _clockTimer?.Stop();

            base.OnClosed(e);
        }
    }
}