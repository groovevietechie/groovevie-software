using System.Windows;
using System.Windows.Controls;
using GroovevieSoftware.Services;
using GroovevieSoftware.Models;

namespace GroovevieSoftware.Views
{
    public partial class LandingPage : UserControl
    {
        private readonly SupabaseService _supabaseService;

        public event EventHandler<Business>? BusinessConnected;

        public LandingPage()
        {
            InitializeComponent();
            _supabaseService = new SupabaseService();
        }

        private async void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            string accessCode = AccessCodeTextBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(accessCode))
            {
                ShowStatus("Please enter your business's slug.", true);
                return;
            }

            try
            {
                ConnectButton.IsEnabled = false;
                ConnectButton.Content = "🔄 Connecting...";
                ShowStatus("Testing connection...", false);

                // Test connection first
                bool connectionOk = await _supabaseService.TestConnection();
                if (!connectionOk)
                {
                    ShowStatus("❌ Unable to connect to database. Please check your internet connection.", true);
                    return;
                }

                ShowStatus("✅ Connection OK. Searching for business...", false);

                Business? business = await _supabaseService.GetBusinessByAccessCode(accessCode);
                if (business != null)
                {
                    ShowStatus($"✅ Access granted! Welcome to {business.Name}", false);
                    await Task.Delay(800); // Brief success display
                    BusinessConnected?.Invoke(this, business);
                }
                else
                {
                    ShowStatus($"❌ No business found with slug '{accessCode}'. Please check and try again.", true);
                    AccessCodeTextBox.Focus();
                    AccessCodeTextBox.SelectAll();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                
                string errorMessage = "Connection failed: ";
                if (ex.Message.Contains("network") || ex.Message.Contains("timeout") || ex.Message.Contains("HttpRequestException"))
                {
                    errorMessage += "Network error. Please check your internet connection.";
                }
                else if (ex.Message.Contains("unauthorized") || ex.Message.Contains("authentication") || ex.Message.Contains("401"))
                {
                    errorMessage += "Authentication failed. Please try again.";
                }
                else if (ex.Message.Contains("database") || ex.Message.Contains("connection"))
                {
                    errorMessage += "Database connection error. Please try again.";
                }
                else
                {
                    errorMessage += $"Unexpected error: {ex.Message}";
                }
                
                ShowStatus(errorMessage, true);
            }
            finally
            {
                ConnectButton.IsEnabled = true;
                ConnectButton.Content = "🚀 Connect to Dashboard";
            }
        }

        private void AccessCodeTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                ConnectButton_Click(sender, new RoutedEventArgs());
            }
        }

        private void ShowStatus(string message, bool isError)
        {
            StatusTextBlock.Text = message;
            StatusTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(
                isError ? System.Windows.Media.Color.FromRgb(245, 101, 101) : System.Windows.Media.Color.FromRgb(34, 197, 94));
            StatusTextBlock.Visibility = string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}