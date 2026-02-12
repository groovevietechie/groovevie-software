using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GroovevieSoftware.Views
{
    public partial class PrintPreviewWindow : Window
    {
        private readonly FrameworkElement _printContent;
        private readonly string _documentTitle;

        public PrintPreviewWindow(FrameworkElement printContent, string documentTitle)
        {
            InitializeComponent();
            _printContent = printContent;
            _documentTitle = documentTitle;
            
            DocumentTitleText.Text = documentTitle;
            PreviewContent.Content = _printContent;
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var printDialog = new PrintDialog();
                
                if (printDialog.ShowDialog() == true)
                {
                    // Create a new visual element specifically for printing (not connected to the visual tree)
                    var printVisual = CreatePrintVisual();
                    
                    // Get the printable area of the selected printer
                    var printCapabilities = printDialog.PrintQueue.GetPrintCapabilities(printDialog.PrintTicket);
                    var pageSize = new Size(printCapabilities.PageImageableArea.ExtentWidth, 
                                          printCapabilities.PageImageableArea.ExtentHeight);
                    
                    // Measure and arrange the print content to fit the printer's page size
                    printVisual.Measure(pageSize);
                    printVisual.Arrange(new Rect(0, 0, pageSize.Width, pageSize.Height));
                    
                    // Print the document
                    printDialog.PrintVisual(printVisual, _documentTitle);
                    
                    MessageBox.Show("Document has been sent to the printer successfully.", "Print Successful", 
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to print document: {ex.Message}\n\nPlease ensure your printer is connected and try again.", "Print Error", 
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private FrameworkElement CreatePrintVisual()
        {
            // Create a completely new visual element for printing
            // This avoids the "child from parent Visual" error
            var printContainer = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(20),
                Child = CloneContentForPrinting()
            };
            
            return printContainer;
        }

        private FrameworkElement CloneContentForPrinting()
        {
            // Create a new instance of the content specifically for printing
            // This ensures it's not connected to any existing visual tree
            if (_printContent is Grid originalGrid)
            {
                return CloneGrid(originalGrid);
            }
            else
            {
                // For other content types, create a simple text representation
                return new TextBlock
                {
                    Text = _documentTitle,
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };
            }
        }

        private Grid CloneGrid(Grid original)
        {
            var clonedGrid = new Grid
            {
                Background = original.Background,
                Margin = original.Margin,
                Width = original.Width,
                MaxWidth = original.MaxWidth
            };

            // Clone row definitions
            foreach (var rowDef in original.RowDefinitions)
            {
                clonedGrid.RowDefinitions.Add(new RowDefinition { Height = rowDef.Height });
            }

            // Clone column definitions
            foreach (var colDef in original.ColumnDefinitions)
            {
                clonedGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = colDef.Width });
            }

            // Clone children
            foreach (UIElement child in original.Children)
            {
                var clonedChild = CloneUIElement(child);
                if (clonedChild != null)
                {
                    Grid.SetRow(clonedChild, Grid.GetRow(child));
                    Grid.SetColumn(clonedChild, Grid.GetColumn(child));
                    Grid.SetRowSpan(clonedChild, Grid.GetRowSpan(child));
                    Grid.SetColumnSpan(clonedChild, Grid.GetColumnSpan(child));
                    clonedGrid.Children.Add(clonedChild);
                }
            }

            return clonedGrid;
        }

        private UIElement? CloneUIElement(UIElement element)
        {
            return element switch
            {
                StackPanel sp => CloneStackPanel(sp),
                TextBlock tb => CloneTextBlock(tb),
                Border border => CloneBorder(border),
                Grid grid => CloneGrid(grid),
                _ => new TextBlock { Text = element.GetType().Name, FontSize = 12 }
            };
        }

        private StackPanel CloneStackPanel(StackPanel original)
        {
            var cloned = new StackPanel
            {
                Orientation = original.Orientation,
                Margin = original.Margin,
                HorizontalAlignment = original.HorizontalAlignment,
                VerticalAlignment = original.VerticalAlignment
            };

            foreach (UIElement child in original.Children)
            {
                var clonedChild = CloneUIElement(child);
                if (clonedChild != null)
                {
                    cloned.Children.Add(clonedChild);
                }
            }

            return cloned;
        }

        private TextBlock CloneTextBlock(TextBlock original)
        {
            return new TextBlock
            {
                Text = original.Text,
                FontSize = original.FontSize,
                FontWeight = original.FontWeight,
                FontStyle = original.FontStyle,
                Foreground = original.Foreground,
                Background = original.Background,
                Margin = original.Margin,
                Padding = original.Padding,
                HorizontalAlignment = original.HorizontalAlignment,
                VerticalAlignment = original.VerticalAlignment,
                TextAlignment = original.TextAlignment,
                TextWrapping = original.TextWrapping,
                Width = original.Width,
                Height = original.Height
            };
        }

        private Border CloneBorder(Border original)
        {
            var cloned = new Border
            {
                Background = original.Background,
                BorderBrush = original.BorderBrush,
                BorderThickness = original.BorderThickness,
                Margin = original.Margin,
                Padding = original.Padding,
                HorizontalAlignment = original.HorizontalAlignment,
                VerticalAlignment = original.VerticalAlignment,
                Width = original.Width,
                Height = original.Height
            };

            if (original.Child != null)
            {
                var clonedChild = CloneUIElement(original.Child);
                if (clonedChild != null)
                {
                    cloned.Child = clonedChild;
                }
            }

            return cloned;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}