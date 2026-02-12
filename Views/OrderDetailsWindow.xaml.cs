using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Text;
using GroovevieSoftware.Models;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Views
{
    public partial class OrderDetailsWindow : Window
    {
        private readonly OrderDetails _orderDetails;

        public OrderDetailsWindow(OrderDetails orderDetails)
        {
            InitializeComponent();
            _orderDetails = orderDetails;
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            OrderIdText.Text = $"Order ID: {_orderDetails.Id}";
            SeatText.Text = _orderDetails.SeatLabel;
            StatusText.Text = _orderDetails.Status;
            TotalText.Text = _orderDetails.TotalAmountNaira;
            CreatedText.Text = _orderDetails.CreatedAt.ToString("g");
            PaymentMethodText.Text = _orderDetails.PaymentMethodDisplay;
            PaymentStatusText.Text = _orderDetails.PaymentStatus;
            NotesText.Text = string.IsNullOrEmpty(_orderDetails.CustomerNote) ? "No notes provided" : _orderDetails.CustomerNote;
            
            // Display detailed order items
            LoadOrderItems();

            // Set status color
            SetStatusColor(_orderDetails.Status);
        }

        private void LoadOrderItems()
        {
            var items = _orderDetails.OrderItemDetails;
            if (items.Count == 0)
            {
                OrderItemsText.Text = "No items found";
                return;
            }

            var itemsText = new StringBuilder();
            foreach (var item in items)
            {
                // Display item name, quantity and price
                itemsText.AppendLine($"• {item.ItemDisplay} - {item.TotalPriceNaira}");
                
                // Display selected options if any
                if (item.HasOptions)
                {
                    foreach (var option in item.SelectedOptions!)
                    {
                        itemsText.AppendLine($"    ◦ {option.OptionDisplay}");
                    }
                }
                
                // Display item note if any
                if (!string.IsNullOrEmpty(item.ItemNote))
                {
                    itemsText.AppendLine($"    Note: {item.ItemNote}");
                }
                
                // Add spacing between items
                itemsText.AppendLine();
            }
            
            OrderItemsText.Text = itemsText.ToString().Trim();
        }

        private void SetStatusColor(string status)
        {
            Color backgroundColor;
            Color textColor = Colors.Black;

            switch (status.ToLower())
            {
                case "new":
                    backgroundColor = Color.FromRgb(254, 243, 199); // Yellow
                    break;
                case "accepted":
                    backgroundColor = Color.FromRgb(219, 234, 254); // Blue
                    break;
                case "preparing":
                    backgroundColor = Color.FromRgb(254, 215, 170); // Orange
                    break;
                case "ready":
                    backgroundColor = Color.FromRgb(187, 247, 208); // Green
                    break;
                case "served":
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

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Create a printable document
                var printDocument = CreatePrintableOrderDocument();
                
                // Show print preview
                var previewWindow = new PrintPreviewWindow(printDocument, $"Order Receipt - {_orderDetails.Id}");
                previewWindow.Owner = this;
                previewWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to prepare print document: {ex.Message}", "Print Error", 
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private FrameworkElement CreatePrintableOrderDocument()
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

            // Header - Adaptive for all printer types
            var header = new StackPanel();
            header.Children.Add(new TextBlock
            {
                Text = "ORDER RECEIPT",
                FontSize = 14, // Balanced font size for all printers
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 6),
                TextWrapping = TextWrapping.Wrap
            });
            header.Children.Add(new TextBlock
            {
                Text = $"Order ID: {_orderDetails.Id.ToString().Substring(0, 8)}", // Shortened ID
                FontSize = 11,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap
            });
            header.Children.Add(new TextBlock
            {
                Text = $"{_orderDetails.CreatedAt:dd/MM/yyyy HH:mm}",
                FontSize = 10,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap
            });
            // Add separator line
            header.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Margin = new Thickness(0, 6, 0, 6)
            });
            Grid.SetRow(header, 0);
            document.Children.Add(header);

            // Order Information - Adaptive layout for all printers
            var orderInfo = new StackPanel();
            
            var infoItems = new[]
            {
                ("Seat:", _orderDetails.SeatLabel),
                ("Status:", _orderDetails.Status.ToUpper()),
                ("Payment:", _orderDetails.PaymentMethodDisplay),
                ("Pay Status:", _orderDetails.PaymentStatus)
            };

            foreach (var (label, value) in infoItems)
            {
                var infoLine = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
                infoLine.Children.Add(new TextBlock
                {
                    Text = label,
                    FontSize = 10,
                    FontWeight = FontWeights.SemiBold,
                    Width = 80,
                    TextWrapping = TextWrapping.Wrap
                });
                infoLine.Children.Add(new TextBlock
                {
                    Text = value,
                    FontSize = 10,
                    TextWrapping = TextWrapping.Wrap
                });
                orderInfo.Children.Add(infoLine);
            }
            
            // Add separator line
            orderInfo.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Margin = new Thickness(0, 6, 0, 6)
            });
            
            Grid.SetRow(orderInfo, 2);
            document.Children.Add(orderInfo);

            // Order Items - Adaptive layout for all printers
            var itemsSection = new StackPanel();

            var items = _orderDetails.OrderItemDetails;
            if (items.Count > 0)
            {
                foreach (var item in items)
                {
                    var itemPanel = new StackPanel { Margin = new Thickness(0, 3, 0, 3) };
                    
                    // Item name and quantity on one line
                    var itemHeader = new StackPanel { Orientation = Orientation.Horizontal };
                    itemHeader.Children.Add(new TextBlock
                    {
                        Text = $"{item.MenuItemName}",
                        FontSize = 10,
                        FontWeight = FontWeights.SemiBold,
                        TextWrapping = TextWrapping.Wrap,
                        Width = 200
                    });
                    itemHeader.Children.Add(new TextBlock
                    {
                        Text = $"x{item.Quantity}",
                        FontSize = 10,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Width = 40
                    });
                    itemPanel.Children.Add(itemHeader);
                    
                    // Selected options if any
                    if (item.HasOptions)
                    {
                        foreach (var option in item.SelectedOptions!)
                        {
                            itemPanel.Children.Add(new TextBlock
                            {
                                Text = $"  • {option.OptionDisplay}",
                                FontSize = 9,
                                FontStyle = FontStyles.Italic,
                                Foreground = Brushes.Gray,
                                TextWrapping = TextWrapping.Wrap,
                                Margin = new Thickness(10, 1, 0, 1)
                            });
                        }
                    }
                    
                    // Price on separate line, right-aligned
                    itemPanel.Children.Add(new TextBlock
                    {
                        Text = item.TotalPriceNaira,
                        FontSize = 10,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        FontWeight = FontWeights.SemiBold
                    });
                    
                    // Item note if exists
                    if (!string.IsNullOrEmpty(item.ItemNote))
                    {
                        itemPanel.Children.Add(new TextBlock
                        {
                            Text = $"Note: {item.ItemNote}",
                            FontSize = 9,
                            FontStyle = FontStyles.Italic,
                            Foreground = Brushes.Gray,
                            TextWrapping = TextWrapping.Wrap,
                            Margin = new Thickness(0, 2, 0, 0)
                        });
                    }
                    
                    itemsSection.Children.Add(itemPanel);
                }
            }
            else
            {
                itemsSection.Children.Add(new TextBlock
                {
                    Text = "No items found",
                    FontSize = 10,
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
            }

            Grid.SetRow(itemsSection, 4);
            document.Children.Add(itemsSection);

            // Total - Prominent display for all printers
            var totalSection = new StackPanel();
            totalSection.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Margin = new Thickness(0, 6, 0, 6)
            });
            totalSection.Children.Add(new TextBlock
            {
                Text = $"TOTAL: {_orderDetails.TotalAmountNaira}",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 4)
            });
            totalSection.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Margin = new Thickness(0, 6, 0, 6)
            });
            Grid.SetRow(totalSection, 6);
            document.Children.Add(totalSection);

            // Customer Notes - Adaptive for all printers
            if (!string.IsNullOrEmpty(_orderDetails.CustomerNote))
            {
                var notesSection = new StackPanel();
                notesSection.Children.Add(new TextBlock
                {
                    Text = "NOTES:",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 3)
                });
                notesSection.Children.Add(new TextBlock
                {
                    Text = _orderDetails.CustomerNote,
                    FontSize = 9,
                    TextWrapping = TextWrapping.Wrap,
                    FontStyle = FontStyles.Italic
                });
                Grid.SetRow(notesSection, 8);
                document.Children.Add(notesSection);
            }

            // Footer with thank you message
            var footer = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            footer.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Margin = new Thickness(0, 6, 0, 6)
            });
            footer.Children.Add(new TextBlock
            {
                Text = "Thank you for your order!",
                FontSize = 10,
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