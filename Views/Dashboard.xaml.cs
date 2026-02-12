using System.Windows;
using System.Windows.Controls;
using GroovevieSoftware.Services;
using GroovevieSoftware.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Win32;
using System.IO;
using System.Text;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Views
{
    public enum DashboardFilterType
    {
        Today,
        Yesterday,
        ThisWeek,
        ThisMonth,
        CustomDate
    }

    public partial class Dashboard : UserControl, INotifyPropertyChanged
    {
        private readonly SupabaseService _supabaseService;
        private Business _currentBusiness;
        private ObservableCollection<OrderDetails> _allOrders = new ObservableCollection<OrderDetails>();
        private ObservableCollection<ServiceBooking> _allBookings = new ObservableCollection<ServiceBooking>();
        private DashboardFilterType _currentFilter = DashboardFilterType.Today;
        private DateTime _selectedDate = DateTime.Today;

        public ObservableCollection<OrderDetails> Orders { get; set; } = new ObservableCollection<OrderDetails>();
        public ObservableCollection<ServiceBooking> Bookings { get; set; } = new ObservableCollection<ServiceBooking>();

        public event EventHandler? AnalyticsRequested;
        public event EventHandler? LogoutRequested;
        public event PropertyChangedEventHandler? PropertyChanged;

        public Dashboard(Business business)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Initializing Dashboard for business: {business?.Name ?? "null"}");
                
                InitializeComponent();
                _supabaseService = new SupabaseService();
                
                if (business == null)
                {
                    System.Diagnostics.Debug.WriteLine("Error: Business object is null");
                    throw new ArgumentNullException(nameof(business), "Business cannot be null");
                }
                
                _currentBusiness = business;
                BusinessNameTextBlock.Text = business.Name ?? "Unknown Business";
                System.Diagnostics.Debug.WriteLine($"Business name set: {business.Name}");
                
                // Load business logo safely
                LoadBusinessLogo(business.LogoUrl);
                
                DataContext = this;
                
                // Initialize date picker to today
                SelectedDatePicker.SelectedDate = DateTime.Today;
                _selectedDate = DateTime.Today;
                
                // Set initial filter to Today
                SetActiveFilterButton(TodayButton);
                UpdateCardLabels();
                
                // Setup real-time subscriptions
                SetupRealtimeUpdates();
                LoadData();
                
                System.Diagnostics.Debug.WriteLine("Dashboard initialization completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Dashboard constructor: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                throw; // Re-throw to let the calling method handle it
            }
        }

        private void LoadBusinessLogo(string? logoUrl)
        {
            try
            {
                if (!string.IsNullOrEmpty(logoUrl))
                {
                    System.Diagnostics.Debug.WriteLine($"Loading business logo from: {logoUrl}");
                    var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(logoUrl);
                    bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    BusinessLogoImage.Source = bitmap;
                    System.Diagnostics.Debug.WriteLine("Business logo loaded successfully");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Logo URL is null or empty, loading default logo");
                    LoadDefaultLogo();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load business logo: {ex.Message}");
                LoadDefaultLogo();
            }
        }

        private void LoadDefaultLogo()
        {
            try
            {
                // Set default logo from assets
                var defaultBitmap = new System.Windows.Media.Imaging.BitmapImage();
                defaultBitmap.BeginInit();
                defaultBitmap.UriSource = new Uri("pack://application:,,,/Assets/logo.jpg");
                defaultBitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                defaultBitmap.EndInit();
                BusinessLogoImage.Source = defaultBitmap;
                System.Diagnostics.Debug.WriteLine("Default logo loaded successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load default logo: {ex.Message}");
                BusinessLogoImage.Source = null;
            }
        }

        private async void SetupRealtimeUpdates()
        {
            try
            {
                if (_currentBusiness == null)
                {
                    System.Diagnostics.Debug.WriteLine("Cannot setup real-time updates: _currentBusiness is null");
                    UpdateConnectionStatus("Connection Failed", false);
                    return;
                }

                // Update status to connecting
                UpdateConnectionStatus("Connecting...", false);
                
                // Subscribe to real-time events
                _supabaseService.NewOrderReceived += OnNewOrderReceived;
                _supabaseService.NewBookingReceived += OnNewBookingReceived;
                _supabaseService.OrderStatusUpdated += OnOrderStatusUpdated;
                _supabaseService.BookingStatusUpdated += OnBookingStatusUpdated;

                // Setup real-time subscriptions for this business
                await _supabaseService.SetupRealtimeSubscriptions(_currentBusiness.Id);
                
                // Update status to connected
                UpdateConnectionStatus("Live Updates Active", true);
                System.Diagnostics.Debug.WriteLine("Real-time updates setup completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Real-time setup error: {ex.Message}");
                UpdateConnectionStatus("Connection Failed", false);
            }
        }

        private void UpdateConnectionStatus(string status, bool isConnected)
        {
            try
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (LiveStatusText != null)
                    {
                        LiveStatusText.Text = status;
                    }
                    
                    if (LiveIndicator != null)
                    {
                        LiveIndicator.Fill = new System.Windows.Media.SolidColorBrush(
                            isConnected ? System.Windows.Media.Color.FromRgb(16, 185, 129) : // Green
                                         System.Windows.Media.Color.FromRgb(239, 68, 68));     // Red
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating connection status: {ex.Message}");
            }
        }

        private void OnNewOrderReceived(object? sender, OrderDetails newOrder)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    // Check if this order already exists to prevent duplicates
                    if (_allOrders.Any(o => o.Id == newOrder.Id))
                    {
                        System.Diagnostics.Debug.WriteLine($"Order {newOrder.Id} already exists, skipping duplicate");
                        return;
                    }

                    // Add to the beginning of all orders collection
                    _allOrders.Insert(0, newOrder);
                    
                    // Check if it should be visible based on current date filter
                    var (startDate, endDate) = GetDateRange();
                    if (newOrder.CreatedAt.Date >= startDate.Date && newOrder.CreatedAt.Date <= endDate.Date)
                    {
                        // Check if it should be visible based on current status filter
                        var currentFilter = OrderFilterComboBox?.SelectedItem as ComboBoxItem;
                        var filterText = currentFilter?.Content?.ToString() ?? "All Orders";
                        
                        if (filterText == "All Orders" || 
                            string.Equals(newOrder.Status, filterText, StringComparison.OrdinalIgnoreCase))
                        {
                            // Check if already in filtered collection to prevent duplicates
                            if (!Orders.Any(o => o.Id == newOrder.Id))
                            {
                                Orders.Insert(0, newOrder);
                            }
                        }
                    }
                    
                    UpdateStatistics();
                    
                    // Show notification toast
                    NotificationService.ShowInfo(
                        $"🔔 New Order Received!\n\n" +
                        $"Seat: {newOrder.SeatLabel}\n" +
                        $"Total: {newOrder.TotalAmountNaira}\n" +
                        $"Time: {newOrder.CreatedAt:HH:mm}", 
                        "New Order Alert");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error handling new order: {ex.Message}");
                }
            });
        }

        private void OnNewBookingReceived(object? sender, ServiceBooking newBooking)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    // Check if this booking already exists to prevent duplicates
                    if (_allBookings.Any(b => b.Id == newBooking.Id))
                    {
                        System.Diagnostics.Debug.WriteLine($"Booking {newBooking.Id} already exists, skipping duplicate");
                        return;
                    }

                    // Add to the beginning of all bookings collection
                    _allBookings.Insert(0, newBooking);
                    
                    // Check if it should be visible based on current date filter
                    var (startDate, endDate) = GetDateRange();
                    if (newBooking.CreatedAt.Date >= startDate.Date && newBooking.CreatedAt.Date <= endDate.Date)
                    {
                        // Check if it should be visible based on current status filter
                        var currentFilter = BookingFilterComboBox?.SelectedItem as ComboBoxItem;
                        var filterText = currentFilter?.Content?.ToString() ?? "All Bookings";
                        
                        if (filterText == "All Bookings" || 
                            string.Equals(newBooking.Status, filterText.Replace(" ", "").ToLowerInvariant(), StringComparison.OrdinalIgnoreCase))
                        {
                            // Check if already in filtered collection to prevent duplicates
                            if (!Bookings.Any(b => b.Id == newBooking.Id))
                            {
                                Bookings.Insert(0, newBooking);
                            }
                        }
                    }
                    
                    UpdateStatistics();
                    
                    // Show notification toast
                    NotificationService.ShowInfo(
                        $"📅 New Booking Received!\n\n" +
                        $"Customer: {newBooking.CustomerName}\n" +
                        $"Service: {newBooking.ServiceTypeDisplay}\n" +
                        $"Event Date: {newBooking.EventDate:MMM dd}\n" +
                        $"Total: {newBooking.TotalAmountNaira}", 
                        "New Booking Alert");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error handling new booking: {ex.Message}");
                }
            });
        }

        private void OnOrderStatusUpdated(object? sender, OrderDetails updatedOrder)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    // Find and update the existing order
                    var existingOrder = _allOrders.FirstOrDefault(o => o.Id == updatedOrder.Id);
                    if (existingOrder != null)
                    {
                        existingOrder.Status = updatedOrder.Status;
                        UpdateStatistics();
                        
                        // Refresh the filtered view if needed
                        RefreshFilteredOrders();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error handling order update: {ex.Message}");
                }
            });
        }

        private void OnBookingStatusUpdated(object? sender, ServiceBooking updatedBooking)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    // Find and update the existing booking
                    var existingBooking = _allBookings.FirstOrDefault(b => b.Id == updatedBooking.Id);
                    if (existingBooking != null)
                    {
                        existingBooking.Status = updatedBooking.Status;
                        UpdateStatistics();
                        
                        // Refresh the filtered view if needed
                        RefreshFilteredBookings();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error handling booking update: {ex.Message}");
                }
            });
        }

        private void RefreshFilteredOrders()
        {
            FilterDataByDate(); // Use the unified filtering method
        }

        private void RefreshFilteredBookings()
        {
            FilterDataByDate(); // Use the unified filtering method
        }

        private async void LoadData()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Loading data for business ID: {_currentBusiness?.Id}");
                
                if (_currentBusiness == null)
                {
                    System.Diagnostics.Debug.WriteLine("Error: _currentBusiness is null in LoadData");
                    return;
                }

                var orders = await _supabaseService.GetOrdersByBusinessId(_currentBusiness.Id);
                var bookings = await _supabaseService.GetServiceBookingsByBusinessId(_currentBusiness.Id);

                System.Diagnostics.Debug.WriteLine($"Loaded {orders.Count} orders and {bookings.Count} bookings");

                _allOrders.Clear();
                foreach (var order in orders)
                {
                    _allOrders.Add(order);
                }

                _allBookings.Clear();
                foreach (var booking in bookings)
                {
                    _allBookings.Add(booking);
                }

                // Apply date filtering to display data
                FilterDataByDate();
                
                System.Diagnostics.Debug.WriteLine("Data loading completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in LoadData: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private (DateTime startDate, DateTime endDate) GetDateRange()
        {
            switch (_currentFilter)
            {
                case DashboardFilterType.Today:
                    return (DateTime.Today, DateTime.Today.AddDays(1).AddTicks(-1));
                
                case DashboardFilterType.Yesterday:
                    var yesterday = DateTime.Today.AddDays(-1);
                    return (yesterday, yesterday.AddDays(1).AddTicks(-1));
                
                case DashboardFilterType.ThisWeek:
                    var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    return (startOfWeek, startOfWeek.AddDays(7).AddTicks(-1));
                
                case DashboardFilterType.ThisMonth:
                    var startOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    return (startOfMonth, startOfMonth.AddMonths(1).AddTicks(-1));
                
                case DashboardFilterType.CustomDate:
                    return (_selectedDate, _selectedDate.AddDays(1).AddTicks(-1));
                
                default:
                    return (DateTime.Today, DateTime.Today.AddDays(1).AddTicks(-1));
            }
        }

        private void SetActiveFilterButton(Button activeButton)
        {
            // Reset all buttons to inactive state
            var buttons = new[] { TodayButton, YesterdayButton, ThisWeekButton, ThisMonthButton };
            foreach (var button in buttons)
            {
                button.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(107, 114, 128)); // Gray
            }
            
            // Set active button
            activeButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(59, 130, 246)); // Blue
        }

        private void UpdateCardLabels()
        {
            string dateLabel;
            switch (_currentFilter)
            {
                case DashboardFilterType.Today:
                    dateLabel = "Today's";
                    DateStatusText.Text = "Showing data for today";
                    break;
                case DashboardFilterType.Yesterday:
                    dateLabel = "Yesterday's";
                    DateStatusText.Text = "Showing data for yesterday";
                    break;
                case DashboardFilterType.ThisWeek:
                    dateLabel = "This Week's";
                    DateStatusText.Text = "Showing data for this week";
                    break;
                case DashboardFilterType.ThisMonth:
                    dateLabel = "This Month's";
                    DateStatusText.Text = "Showing data for this month";
                    break;
                case DashboardFilterType.CustomDate:
                    if (_selectedDate.Date == DateTime.Today)
                    {
                        dateLabel = "Today's";
                        DateStatusText.Text = "Showing data for today";
                    }
                    else if (_selectedDate.Date == DateTime.Today.AddDays(-1))
                    {
                        dateLabel = "Yesterday's";
                        DateStatusText.Text = "Showing data for yesterday";
                    }
                    else
                    {
                        dateLabel = _selectedDate.ToString("MMM dd");
                        DateStatusText.Text = $"Showing data for {_selectedDate:MMM dd, yyyy}";
                    }
                    break;
                default:
                    dateLabel = "Today's";
                    DateStatusText.Text = "Showing data for today";
                    break;
            }
            
            OrdersCardLabel.Text = $"{dateLabel} Orders";
            BookingsCardLabel.Text = $"{dateLabel} Bookings";
            RevenueCardLabel.Text = $"{dateLabel} Revenue";
        }

        private void FilterDataByDate()
        {
            // Get date range based on current filter
            var (startDate, endDate) = GetDateRange();
            
            // Filter orders for selected date range
            var filteredOrders = _allOrders.Where(o => o.CreatedAt.Date >= startDate.Date && o.CreatedAt.Date <= endDate.Date).ToList();
            
            // Apply current status filter if any
            var currentOrderFilter = OrderFilterComboBox?.SelectedItem as ComboBoxItem;
            var orderFilterText = currentOrderFilter?.Content?.ToString() ?? "All Orders";
            
            Orders.Clear();
            if (orderFilterText == "All Orders")
            {
                foreach (var order in filteredOrders)
                    Orders.Add(order);
            }
            else
            {
                var statusFilteredOrders = filteredOrders.Where(o => 
                    string.Equals(o.Status, orderFilterText, StringComparison.OrdinalIgnoreCase));
                foreach (var order in statusFilteredOrders)
                    Orders.Add(order);
            }
            
            // Filter bookings for selected date range
            var filteredBookings = _allBookings.Where(b => b.CreatedAt.Date >= startDate.Date && b.CreatedAt.Date <= endDate.Date).ToList();
            
            // Apply current status filter if any
            var currentBookingFilter = BookingFilterComboBox?.SelectedItem as ComboBoxItem;
            var bookingFilterText = currentBookingFilter?.Content?.ToString() ?? "All Bookings";
            
            Bookings.Clear();
            if (bookingFilterText == "All Bookings")
            {
                foreach (var booking in filteredBookings)
                    Bookings.Add(booking);
            }
            else
            {
                string statusFilter = bookingFilterText.Replace(" ", "").ToLowerInvariant();
                if (statusFilter == "inprogress") statusFilter = "inProgress";
                
                var statusFilteredBookings = filteredBookings.Where(b => 
                    string.Equals(b.Status, statusFilter, StringComparison.OrdinalIgnoreCase));
                foreach (var booking in statusFilteredBookings)
                    Bookings.Add(booking);
            }
            
            UpdateStatistics();
            
            // Log the filtering results for debugging
            System.Diagnostics.Debug.WriteLine($"Filtered data for {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}: {Orders.Count} orders, {Bookings.Count} bookings");
        }

        private void UpdateStatistics()
        {
            // Get date range based on current filter
            var (startDate, endDate) = GetDateRange();
            
            // Filter data for selected date range
            var filteredOrders = _allOrders.Where(o => o.CreatedAt.Date >= startDate.Date && o.CreatedAt.Date <= endDate.Date).ToList();
            var filteredBookings = _allBookings.Where(b => b.CreatedAt.Date >= startDate.Date && b.CreatedAt.Date <= endDate.Date).ToList();
            
            // Update stat cards with filtered data
            TotalOrdersText.Text = filteredOrders.Count.ToString();
            PendingOrdersText.Text = filteredOrders.Count(o => o.Status == "new" || o.Status == "accepted" || o.Status == "preparing").ToString();
            TotalBookingsText.Text = filteredBookings.Count.ToString();
            
            var filteredRevenue = filteredOrders.Where(o => o.Status == "served").Sum(o => o.TotalAmount) +
                                 filteredBookings.Where(b => b.Status == "completed").Sum(b => b.TotalAmount);
            TotalRevenueText.Text = CurrencyHelper.FormatNaira(filteredRevenue);
            
            // Update card labels based on selected filter
            UpdateCardLabels();
        }

        private async void OrderStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.DataContext is OrderDetails order && comboBox.SelectedItem is ComboBoxItem item)
            {
                string? newStatus = item.Content?.ToString();
                if (string.IsNullOrEmpty(newStatus) || newStatus == order.Status) return;

                try
                {
                    bool success = await _supabaseService.UpdateOrderStatus(order.Id, newStatus);
                    if (success)
                    {
                        order.Status = newStatus;
                        UpdateStatistics();
                        
                        // Show success message
                        MessageBox.Show($"Order status updated to '{newStatus}'", "Success", 
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update order status.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        comboBox.SelectedValue = order.Status;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update order status: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    comboBox.SelectedValue = order.Status;
                }
            }
        }

        private async void BookingStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.DataContext is ServiceBooking booking && comboBox.SelectedItem is ComboBoxItem item)
            {
                string? newStatus = item.Content?.ToString();
                if (string.IsNullOrEmpty(newStatus) || newStatus == booking.Status) return;

                try
                {
                    bool success = await _supabaseService.UpdateServiceBookingStatus(booking.Id, newStatus);
                    if (success)
                    {
                        booking.Status = newStatus;
                        UpdateStatistics();
                        
                        // Show success message
                        MessageBox.Show($"Booking status updated to '{newStatus}'", "Success", 
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update booking status.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        comboBox.SelectedValue = booking.Status;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update booking status: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    comboBox.SelectedValue = booking.Status;
                }
            }
        }

        private void OrderFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterDataByDate(); // This will now apply both date and status filters
        }

        private void BookingFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterDataByDate(); // This will now apply both date and status filters
        }

        // Date Filter Event Handlers
        private void TodayButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = DashboardFilterType.Today;
            _selectedDate = DateTime.Today;
            SelectedDatePicker.SelectedDate = DateTime.Today;
            SetActiveFilterButton(TodayButton);
            FilterDataByDate();
        }

        private void YesterdayButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = DashboardFilterType.Yesterday;
            _selectedDate = DateTime.Today.AddDays(-1);
            SelectedDatePicker.SelectedDate = DateTime.Today.AddDays(-1);
            SetActiveFilterButton(YesterdayButton);
            FilterDataByDate();
        }

        private void ThisWeekButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = DashboardFilterType.ThisWeek;
            _selectedDate = DateTime.Today;
            SelectedDatePicker.SelectedDate = DateTime.Today;
            SetActiveFilterButton(ThisWeekButton);
            FilterDataByDate();
        }

        private void ThisMonthButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = DashboardFilterType.ThisMonth;
            _selectedDate = DateTime.Today;
            SelectedDatePicker.SelectedDate = DateTime.Today;
            SetActiveFilterButton(ThisMonthButton);
            FilterDataByDate();
        }

        private void SelectedDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectedDatePicker.SelectedDate.HasValue)
            {
                _selectedDate = SelectedDatePicker.SelectedDate.Value;
                // Don't automatically apply - wait for Apply button click
            }
        }

        private void ApplyDateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!SelectedDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a date.", "Invalid Date", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentFilter = DashboardFilterType.CustomDate;
            _selectedDate = SelectedDatePicker.SelectedDate.Value;
            
            // Reset all filter buttons to inactive
            var buttons = new[] { TodayButton, YesterdayButton, ThisWeekButton, ThisMonthButton };
            foreach (var button in buttons)
            {
                button.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(107, 114, 128)); // Gray
            }
            
            FilterDataByDate();
        }

        private void ViewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is OrderDetails orderDetails)
            {
                var orderDetailsWindow = new OrderDetailsWindow(orderDetails);
                orderDetailsWindow.Owner = Window.GetWindow(this);
                orderDetailsWindow.ShowDialog();
            }
        }

        private void ViewBookingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is ServiceBooking booking)
            {
                var bookingDetailsWindow = new BookingDetailsWindow(booking);
                bookingDetailsWindow.Owner = Window.GetWindow(this);
                bookingDetailsWindow.ShowDialog();
            }
        }

        private void ExportOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    DefaultExt = "csv",
                    FileName = $"Orders_{_currentBusiness.Name}_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var csv = new StringBuilder();
                    csv.AppendLine("Order ID,Seat,Status,Total,Created");
                    
                    foreach (var order in Orders)
                    {
                        csv.AppendLine($"{order.Id},{order.SeatLabel},{order.Status},{order.TotalAmount},{order.CreatedAt:g}");
                    }
                    
                    File.WriteAllText(saveDialog.FileName, csv.ToString());
                    MessageBox.Show($"Orders exported successfully to {saveDialog.FileName}", "Export Complete", 
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export orders: {ex.Message}", "Export Error", 
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportBookingsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    DefaultExt = "csv",
                    FileName = $"Bookings_{_currentBusiness.Name}_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var csv = new StringBuilder();
                    csv.AppendLine("Booking ID,Customer,Service,Status,Event Date,Total,Created");
                    
                    foreach (var booking in Bookings)
                    {
                        csv.AppendLine($"{booking.Id},{booking.CustomerName},{booking.ServiceType},{booking.Status},{booking.EventDate:d},{booking.TotalAmount},{booking.CreatedAt:g}");
                    }
                    
                    File.WriteAllText(saveDialog.FileName, csv.ToString());
                    MessageBox.Show($"Bookings exported successfully to {saveDialog.FileName}", "Export Complete", 
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export bookings: {ex.Message}", "Export Error", 
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EmailConfigButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var emailConfigWindow = new EmailConfigWindow();
                emailConfigWindow.Owner = Window.GetWindow(this);
                emailConfigWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                NotificationService.ShowError($"Failed to open email configuration: {ex.Message}", "Error");
            }
        }

        private void AnalyticsButton_Click(object sender, RoutedEventArgs e)
        {
            AnalyticsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            // Cleanup real-time subscriptions
            CleanupRealtimeSubscriptions();
            LogoutRequested?.Invoke(this, EventArgs.Empty);
        }

        private async void CleanupRealtimeSubscriptions()
        {
            try
            {
                // Unsubscribe from events
                _supabaseService.NewOrderReceived -= OnNewOrderReceived;
                _supabaseService.NewBookingReceived -= OnNewBookingReceived;
                _supabaseService.OrderStatusUpdated -= OnOrderStatusUpdated;
                _supabaseService.BookingStatusUpdated -= OnBookingStatusUpdated;

                // Disconnect real-time
                await _supabaseService.DisconnectRealtime();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Cleanup error: {ex.Message}");
            }
        }
    }
}