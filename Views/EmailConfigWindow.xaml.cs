using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using GroovevieSoftware.Services;
using Microsoft.Extensions.Configuration;

namespace GroovevieSoftware.Views
{
    public partial class EmailConfigWindow : Window
    {
        private readonly string _configPath;

        public EmailConfigWindow()
        {
            InitializeComponent();
            _configPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            LoadCurrentConfiguration();
        }

        private void LoadCurrentConfiguration()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    var config = JsonSerializer.Deserialize<JsonElement>(json);
                    
                    if (config.TryGetProperty("Email", out var emailSection))
                    {
                        if (emailSection.TryGetProperty("SmtpServer", out var smtpServer))
                            SmtpServerTextBox.Text = smtpServer.GetString() ?? "smtp.gmail.com";
                        
                        if (emailSection.TryGetProperty("SmtpPort", out var smtpPort))
                            SmtpPortTextBox.Text = smtpPort.GetInt32().ToString();
                        
                        if (emailSection.TryGetProperty("SenderEmail", out var senderEmail))
                            SenderEmailTextBox.Text = senderEmail.GetString() ?? "";
                        
                        if (emailSection.TryGetProperty("SenderName", out var senderName))
                            SenderNameTextBox.Text = senderName.GetString() ?? "Groovevie Software";
                        
                        if (emailSection.TryGetProperty("EnableSsl", out var enableSsl))
                            EnableSslCheckBox.IsChecked = enableSsl.GetBoolean();
                    }
                }
            }
            catch (Exception ex)
            {
                NotificationService.ShowError($"Failed to load current configuration: {ex.Message}", "Configuration Error");
            }
        }

        private async void TestEmailButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
                return;

            var testButton = sender as Button;
            var originalContent = testButton?.Content;
            
            if (testButton != null)
            {
                testButton.Content = "Testing...";
                testButton.IsEnabled = false;
            }

            try
            {
                // Create temporary configuration for testing
                var tempConfig = CreateConfigurationFromInputs();
                var emailService = new EmailService(tempConfig);

                // Create a test booking for email testing
                var testBooking = new Models.ServiceBooking
                {
                    Id = Guid.NewGuid(),
                    CustomerName = "Test Customer",
                    CustomerEmail = SenderEmailTextBox.Text, // Send test email to sender's email
                    CustomerPhone = "+234 123 456 7890",
                    ServiceType = "roomBooking",
                    Status = "confirmed",
                    EventDate = DateTime.Now.AddDays(7),
                    BookingDate = DateTime.Now,
                    NumberOfParticipants = 2,
                    TotalAmount = 50000,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                bool success = await emailService.SendBookingConfirmationAsync(testBooking);

                if (success)
                {
                    NotificationService.ShowSuccess(
                        $"✅ Test email sent successfully!\n\n" +
                        $"Check your inbox at: {SenderEmailTextBox.Text}\n\n" +
                        $"If you don't see the email, check your spam folder.",
                        "Test Email Sent");
                }
                else
                {
                    NotificationService.ShowError(
                        "Test email failed. Please check your configuration and try again.",
                        "Test Failed");
                }
            }
            catch (Exception ex)
            {
                NotificationService.ShowError(
                    $"Test email failed:\n\n{ex.Message}\n\n" +
                    $"Please verify your email settings and network connection.",
                    "Test Failed");
            }
            finally
            {
                if (testButton != null)
                {
                    testButton.Content = originalContent;
                    testButton.IsEnabled = true;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                // Read current configuration
                var currentConfig = new JsonElement();
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    currentConfig = JsonSerializer.Deserialize<JsonElement>(json);
                }

                // Create new configuration object
                var configDict = new Dictionary<string, object>();
                
                // Preserve existing sections
                foreach (var property in currentConfig.EnumerateObject())
                {
                    if (property.Name != "Email")
                    {
                        configDict[property.Name] = JsonSerializer.Deserialize<object>(property.Value.GetRawText());
                    }
                }

                // Add/update email configuration
                configDict["Email"] = new
                {
                    SmtpServer = SmtpServerTextBox.Text.Trim(),
                    SmtpPort = int.Parse(SmtpPortTextBox.Text.Trim()),
                    SenderEmail = SenderEmailTextBox.Text.Trim(),
                    SenderName = SenderNameTextBox.Text.Trim(),
                    SenderPassword = SenderPasswordBox.Password,
                    EnableSsl = EnableSslCheckBox.IsChecked ?? true
                };

                // Write updated configuration
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var updatedJson = JsonSerializer.Serialize(configDict, options);
                File.WriteAllText(_configPath, updatedJson);

                NotificationService.ShowSuccess(
                    "✅ Email configuration saved successfully!\n\n" +
                    "You can now send booking confirmation emails to customers.",
                    "Configuration Saved");

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                NotificationService.ShowError(
                    $"Failed to save configuration:\n\n{ex.Message}",
                    "Save Failed");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(SmtpServerTextBox.Text))
            {
                NotificationService.ShowWarning("Please enter the SMTP server address.", "Validation Error");
                SmtpServerTextBox.Focus();
                return false;
            }

            if (!int.TryParse(SmtpPortTextBox.Text.Trim(), out int port) || port <= 0 || port > 65535)
            {
                NotificationService.ShowWarning("Please enter a valid SMTP port number (1-65535).", "Validation Error");
                SmtpPortTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(SenderEmailTextBox.Text))
            {
                NotificationService.ShowWarning("Please enter your sender email address.", "Validation Error");
                SenderEmailTextBox.Focus();
                return false;
            }

            if (!IsValidEmail(SenderEmailTextBox.Text.Trim()))
            {
                NotificationService.ShowWarning("Please enter a valid email address.", "Validation Error");
                SenderEmailTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(SenderNameTextBox.Text))
            {
                NotificationService.ShowWarning("Please enter the sender name.", "Validation Error");
                SenderNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(SenderPasswordBox.Password))
            {
                NotificationService.ShowWarning("Please enter your email password or app password.", "Validation Error");
                SenderPasswordBox.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private IConfiguration CreateConfigurationFromInputs()
        {
            var configDict = new Dictionary<string, string>
            {
                ["Email:SmtpServer"] = SmtpServerTextBox.Text.Trim(),
                ["Email:SmtpPort"] = SmtpPortTextBox.Text.Trim(),
                ["Email:SenderEmail"] = SenderEmailTextBox.Text.Trim(),
                ["Email:SenderName"] = SenderNameTextBox.Text.Trim(),
                ["Email:SenderPassword"] = SenderPasswordBox.Password,
                ["Email:EnableSsl"] = (EnableSslCheckBox.IsChecked ?? true).ToString()
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(configDict)
                .Build();
        }
    }
}