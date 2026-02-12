using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using GroovevieSoftware.Models;
using GroovevieSoftware.Helpers;
using GroovevieSoftware.Services;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Threading.Tasks;

namespace GroovevieSoftware.Views
{
    public partial class BookingDetailsWindow : Window
    {
        private readonly ServiceBooking _booking;
        private readonly EmailService _emailService;

        public BookingDetailsWindow(ServiceBooking booking)
        {
            InitializeComponent();
            _booking = booking;
            
            // Initialize email service with configuration
            var configuration = LoadConfiguration();
            _emailService = new EmailService(configuration);
            
            LoadBookingDetails();
        }

        private IConfiguration LoadConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            
            return builder.Build();
        }

        private void LoadBookingDetails()
        {
            BookingIdText.Text = $"Booking ID: {_booking.Id}";
            
            // Customer Information
            CustomerNameText.Text = _booking.CustomerName;
            CustomerPhoneText.Text = _booking.CustomerPhone;
            CustomerEmailText.Text = string.IsNullOrEmpty(_booking.CustomerEmail) ? "Not provided" : _booking.CustomerEmail;
            
            // Booking Information
            ServiceTypeText.Text = _booking.ServiceTypeDisplay;
            StatusText.Text = _booking.Status;
            EventDateText.Text = _booking.EventDate.ToString("dddd, MMMM dd, yyyy");
            ParticipantsText.Text = _booking.ParticipantsDisplay;
            TotalText.Text = _booking.TotalAmountNaira;
            
            // Service Details
            ServiceDetailsText.Text = _booking.ServiceDetailsDisplay;
            
            // Timeline
            BookingDateText.Text = _booking.BookingDate.ToString("g");
            CreatedText.Text = _booking.CreatedAt.ToString("g");

            // Set status color
            SetStatusColor(_booking.Status);
        }

        private void SetStatusColor(string status)
        {
            Color backgroundColor;
            Color textColor = Colors.Black;

            switch (status.ToLower())
            {
                case "pending":
                    backgroundColor = Color.FromRgb(254, 243, 199); // Yellow
                    break;
                case "confirmed":
                    backgroundColor = Color.FromRgb(219, 234, 254); // Blue
                    break;
                case "inprogress":
                    backgroundColor = Color.FromRgb(254, 215, 170); // Orange
                    break;
                case "completed":
                    backgroundColor = Color.FromRgb(209, 250, 229); // Light Green
                    break;
                case "cancelled":
                    backgroundColor = Color.FromRgb(254, 202, 202); // Red
                    break;
                default:
                    backgroundColor = Color.FromRgb(243, 244, 246); // Gray
                    break;
            }

            StatusBorder.Background = new SolidColorBrush(backgroundColor);
            StatusText.Foreground = new SolidColorBrush(textColor);
        }

        private async void SendConfirmationButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate customer email
            if (string.IsNullOrEmpty(_booking.CustomerEmail) || _booking.CustomerEmail == "Not provided")
            {
                NotificationService.ShowWarning(
                    $"Cannot send confirmation email to {_booking.CustomerName}.\n\nReason: No email address provided.",
                    "Email Required");
                return;
            }

            // Show confirmation dialog
            var result = NotificationService.ShowConfirmation(
                $"Send booking confirmation email to:\n\n" +
                $"Customer: {_booking.CustomerName}\n" +
                $"Email: {_booking.CustomerEmail}\n" +
                $"Service: {_booking.ServiceTypeDisplay}\n\n" +
                $"Continue?",
                "Send Confirmation Email");

            if (result != MessageBoxResult.Yes)
                return;

            // Disable button and show loading state
            var sendButton = sender as Button;
            var originalContent = sendButton?.Content;
            if (sendButton != null)
            {
                sendButton.Content = "Sending...";
                sendButton.IsEnabled = false;
            }

            try
            {
                // Send email asynchronously
                bool success = await _emailService.SendBookingConfirmationAsync(_booking);

                if (success)
                {
                    NotificationService.ShowSuccess(
                        $"✅ Confirmation email sent successfully!\n\n" +
                        $"Recipient: {_booking.CustomerName}\n" +
                        $"Email: {_booking.CustomerEmail}\n\n" +
                        $"The customer will receive a detailed booking confirmation with all the information.",
                        "Email Sent");
                }
                else
                {
                    NotificationService.ShowError(
                        "Failed to send confirmation email. Please check your email configuration and try again.",
                        "Email Failed");
                }
            }
            catch (ArgumentException ex)
            {
                NotificationService.ShowWarning(ex.Message, "Invalid Email");
            }
            catch (InvalidOperationException ex)
            {
                NotificationService.ShowError(
                    $"Email configuration error:\n\n{ex.Message}\n\n" +
                    $"Please check your email settings in appsettings.json",
                    "Configuration Error");
            }
            catch (Exception ex)
            {
                NotificationService.ShowError(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Email Error");
            }
            finally
            {
                // Restore button state
                if (sendButton != null)
                {
                    sendButton.Content = originalContent;
                    sendButton.IsEnabled = true;
                }
            }
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Create a printable document
                var printDocument = CreatePrintableBookingDocument();
                
                // Show print preview
                var previewWindow = new PrintPreviewWindow(printDocument, $"Booking Details - {_booking.Id}");
                previewWindow.Owner = this;
                previewWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to prepare print document: {ex.Message}", "Print Error", 
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private FrameworkElement CreatePrintableBookingDocument()
        {
            // Create an adaptive layout that works well on different printer types
            var document = new Grid
            {
                Background = Brushes.White,
                Margin = new Thickness(12), // Moderate margin for all printer types
                MaxWidth = 400 // Reasonable max width that works for most printers
            };

            document.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            document.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });
            document.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            document.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });
            document.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            document.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });
            document.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            document.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });
            document.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Header - Optimized for thermal printing
            var header = new StackPanel();
            header.Children.Add(new TextBlock
            {
                Text = "BOOKING RECEIPT",
                FontSize = 12, // Reduced font size for thermal printing
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4),
                TextWrapping = TextWrapping.Wrap
            });
            header.Children.Add(new TextBlock
            {
                Text = $"#{_booking.Id.ToString().Substring(0, 8)}", // Shortened ID
                FontSize = 10,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap
            });
            header.Children.Add(new TextBlock
            {
                Text = $"{_booking.CreatedAt:dd/MM/yy HH:mm}",
                FontSize = 9,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap
            });
            // Add separator line
            header.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Margin = new Thickness(0, 4, 0, 4)
            });
            Grid.SetRow(header, 0);
            document.Children.Add(header);

            // Customer Information - Compact layout for thermal printing
            var customerInfo = new StackPanel();
            
            var customerItems = new[]
            {
                ("Customer:", _booking.CustomerName),
                ("Phone:", _booking.CustomerPhone),
                ("Email:", string.IsNullOrEmpty(_booking.CustomerEmail) ? "Not provided" : _booking.CustomerEmail)
            };

            foreach (var (label, value) in customerItems)
            {
                var infoLine = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 1, 0, 1) };
                infoLine.Children.Add(new TextBlock
                {
                    Text = label,
                    FontSize = 9,
                    FontWeight = FontWeights.SemiBold,
                    Width = 60,
                    TextWrapping = TextWrapping.Wrap
                });
                infoLine.Children.Add(new TextBlock
                {
                    Text = value,
                    FontSize = 9,
                    TextWrapping = TextWrapping.Wrap
                });
                customerInfo.Children.Add(infoLine);
            }
            
            // Add separator line
            customerInfo.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Margin = new Thickness(0, 4, 0, 4)
            });
            
            Grid.SetRow(customerInfo, 2);
            document.Children.Add(customerInfo);

            // Booking Information - Compact layout for thermal printing
            var bookingInfo = new StackPanel();
            
            var bookingItems = new[]
            {
                ("Service:", _booking.ServiceTypeDisplay),
                ("Status:", _booking.Status.ToUpper()),
                ("Event Date:", _booking.EventDate.ToString("dd/MM/yy")),
                ("Participants:", _booking.ParticipantsDisplay),
                ("Booked:", _booking.BookingDate.ToString("dd/MM/yy HH:mm"))
            };

            foreach (var (label, value) in bookingItems)
            {
                var infoLine = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 1, 0, 1) };
                infoLine.Children.Add(new TextBlock
                {
                    Text = label,
                    FontSize = 9,
                    FontWeight = FontWeights.SemiBold,
                    Width = 70,
                    TextWrapping = TextWrapping.Wrap
                });
                infoLine.Children.Add(new TextBlock
                {
                    Text = value,
                    FontSize = 9,
                    TextWrapping = TextWrapping.Wrap
                });
                bookingInfo.Children.Add(infoLine);
            }
            
            // Add separator line
            bookingInfo.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Margin = new Thickness(0, 4, 0, 4)
            });
            
            Grid.SetRow(bookingInfo, 4);
            document.Children.Add(bookingInfo);

            // Service Details - Compact for thermal printing
            var serviceSection = new StackPanel();
            serviceSection.Children.Add(new TextBlock
            {
                Text = "SERVICE DETAILS:",
                FontSize = 9,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 2)
            });
            serviceSection.Children.Add(new TextBlock
            {
                Text = _booking.ServiceDetailsDisplay,
                FontSize = 8,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 4)
            });
            Grid.SetRow(serviceSection, 6);
            document.Children.Add(serviceSection);

            // Total Amount - Prominent display for thermal printing
            var totalSection = new StackPanel();
            totalSection.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Margin = new Thickness(0, 4, 0, 4)
            });
            totalSection.Children.Add(new TextBlock
            {
                Text = $"TOTAL: {_booking.TotalAmountNaira}",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 2)
            });
            
            // Add status-specific information
            if (_booking.Status.ToLower() == "confirmed")
            {
                totalSection.Children.Add(new TextBlock
                {
                    Text = "✓ CONFIRMED",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Green,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 2, 0, 0)
                });
            }
            else if (_booking.Status.ToLower() == "pending")
            {
                totalSection.Children.Add(new TextBlock
                {
                    Text = "⏳ PENDING",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Orange,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 2, 0, 0)
                });
            }
            
            totalSection.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Margin = new Thickness(0, 4, 0, 4)
            });
            
            Grid.SetRow(totalSection, 8);
            document.Children.Add(totalSection);

            // Footer with thank you message
            var footer = new StackPanel { Margin = new Thickness(0, 4, 0, 0) };
            footer.Children.Add(new TextBlock
            {
                Text = "Thank you for your booking!",
                FontSize = 9,
                HorizontalAlignment = HorizontalAlignment.Center,
                FontStyle = FontStyles.Italic
            });
            
            // Add extra row for footer
            document.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(footer, 10);
            document.Children.Add(footer);

            return document;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.P && 
                (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Control) == System.Windows.Input.ModifierKeys.Control)
            {
                PrintButton_Click(sender, new RoutedEventArgs());
                e.Handled = true;
            }
        }
    }
}