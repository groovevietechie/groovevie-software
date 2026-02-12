using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GroovevieSoftware.Services;
using GroovevieSoftware.Models;
using System.Threading.Tasks;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace GroovevieSoftware.Views
{
    public enum AnalyticsFilterType
    {
        Today,
        ThisWeek,
        ThisMonth,
        AllTime,
        CustomRange
    }

    public partial class Analytics : UserControl
    {
        private readonly SupabaseService _supabaseService;
        private Business _currentBusiness;
        private AnalyticsData? _analyticsData;
        private AnalyticsFilterType _currentFilter = AnalyticsFilterType.Today;
        private DateTime _customStartDate = DateTime.Today;
        private DateTime _customEndDate = DateTime.Today;

        public event EventHandler? BackRequested;

        public Analytics(Business business)
        {
            InitializeComponent();
            _supabaseService = new SupabaseService();
            _currentBusiness = business;
            BusinessNameTextBlock.Text = $"{business.Name} - Analytics Dashboard";
            
            // Initialize date pickers
            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today;
            _customStartDate = DateTime.Today;
            _customEndDate = DateTime.Today;
            
            // Set initial filter to Today
            SetActiveFilterButton(TodayFilterButton);
            UpdateFilterStatusText();
            
            LoadAnalytics();
        }

        private async void LoadAnalytics()
        {
            try
            {
                ShowLoading(true);
                
                // Get date range based on current filter
                var (startDate, endDate) = GetDateRange();
                
                _analyticsData = await _supabaseService.GetAnalyticsDataForDateRange(_currentBusiness.Id, startDate, endDate);
                
                UpdateKPIs();
                UpdateCharts();
                UpdatePerformanceMetrics();
                UpdateTopMenuItems();
                
                ShowLoading(false);
            }
            catch (Exception ex)
            {
                ShowLoading(false);
                MessageBox.Show($"Failed to load analytics: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private (DateTime startDate, DateTime endDate) GetDateRange()
        {
            switch (_currentFilter)
            {
                case AnalyticsFilterType.Today:
                    return (DateTime.Today, DateTime.Today.AddDays(1).AddTicks(-1));
                
                case AnalyticsFilterType.ThisWeek:
                    var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    return (startOfWeek, startOfWeek.AddDays(7).AddTicks(-1));
                
                case AnalyticsFilterType.ThisMonth:
                    var startOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    return (startOfMonth, startOfMonth.AddMonths(1).AddTicks(-1));
                
                case AnalyticsFilterType.CustomRange:
                    return (_customStartDate, _customEndDate.AddDays(1).AddTicks(-1));
                
                case AnalyticsFilterType.AllTime:
                default:
                    return (DateTime.MinValue, DateTime.MaxValue);
            }
        }

        private void SetActiveFilterButton(Button activeButton)
        {
            // Reset all buttons to inactive state
            var buttons = new[] { TodayFilterButton, WeekFilterButton, MonthFilterButton, AllTimeFilterButton };
            foreach (var button in buttons)
            {
                button.Background = new SolidColorBrush(Color.FromRgb(107, 114, 128)); // Gray
            }
            
            // Set active button
            activeButton.Background = new SolidColorBrush(Color.FromRgb(59, 130, 246)); // Blue
        }

        private void UpdateFilterStatusText()
        {
            switch (_currentFilter)
            {
                case AnalyticsFilterType.Today:
                    FilterStatusText.Text = "Showing data for today";
                    RevenueTrendTitle.Text = "Revenue Trend (Today)";
                    OrderStatusTitle.Text = "Order Status Breakdown (Today)";
                    MonthlyOverviewTitle.Text = "Hourly Overview (Today)";
                    break;
                case AnalyticsFilterType.ThisWeek:
                    FilterStatusText.Text = "Showing data for this week";
                    RevenueTrendTitle.Text = "Revenue Trend (This Week)";
                    OrderStatusTitle.Text = "Order Status Breakdown (This Week)";
                    MonthlyOverviewTitle.Text = "Daily Overview (This Week)";
                    break;
                case AnalyticsFilterType.ThisMonth:
                    FilterStatusText.Text = "Showing data for this month";
                    RevenueTrendTitle.Text = "Revenue Trend (This Month)";
                    OrderStatusTitle.Text = "Order Status Breakdown (This Month)";
                    MonthlyOverviewTitle.Text = "Daily Overview (This Month)";
                    break;
                case AnalyticsFilterType.CustomRange:
                    FilterStatusText.Text = $"Showing data from {_customStartDate:MMM dd} to {_customEndDate:MMM dd, yyyy}";
                    RevenueTrendTitle.Text = $"Revenue Trend ({_customStartDate:MMM dd} - {_customEndDate:MMM dd})";
                    OrderStatusTitle.Text = "Order Status Breakdown (Custom Range)";
                    MonthlyOverviewTitle.Text = "Period Overview (Custom Range)";
                    break;
                case AnalyticsFilterType.AllTime:
                    FilterStatusText.Text = "Showing all-time data";
                    RevenueTrendTitle.Text = "Revenue Trend (All Time)";
                    OrderStatusTitle.Text = "Order Status Breakdown (All Time)";
                    MonthlyOverviewTitle.Text = "Monthly Overview (All Time)";
                    break;
            }
        }

        private void ShowLoading(bool isLoading)
        {
            LoadingPanel.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
            AnalyticsContent.Visibility = isLoading ? Visibility.Collapsed : Visibility.Visible;
        }

        private void UpdateKPIs()
        {
            if (_analyticsData?.BusinessMetrics == null) return;

            var metrics = _analyticsData.BusinessMetrics;
            
            TotalRevenueText.Text = metrics.TotalRevenueNaira;
            TotalOrdersText.Text = metrics.TotalOrders.ToString();
            TotalBookingsText.Text = metrics.TotalBookings.ToString();
            AverageOrderValueText.Text = metrics.AverageOrderValueNaira;
            PendingOrdersText.Text = metrics.PendingOrders.ToString();
            CompletedOrdersText.Text = metrics.CompletedOrders.ToString();
            TodayOrdersText.Text = metrics.TodayOrders.ToString();
            TodayRevenueText.Text = metrics.TodayRevenueNaira;
        }

        private void UpdateCharts()
        {
            if (_analyticsData == null) return;

            // Revenue Trend Chart
            UpdateRevenueChart();
            
            // Order Status Pie Chart
            UpdateOrderStatusChart();
            
            // Monthly Overview Chart
            UpdateMonthlyChart();
        }

        private void UpdateRevenueChart()
        {
            if (_analyticsData?.DailyMetrics == null) return;

            var values = _analyticsData.DailyMetrics.Select(d => (double)d.Revenue).ToArray();
            var labels = _analyticsData.DailyMetrics.Select(d => d.DateDisplay).ToArray();

            RevenueChart.Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = values,
                    Name = "Daily Revenue",
                    Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 3 },
                    Fill = new SolidColorPaint(SKColors.Green.WithAlpha(50)),
                    GeometryStroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 2 },
                    GeometryFill = new SolidColorPaint(SKColors.White),
                    GeometrySize = 8
                }
            };

            RevenueChart.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = labels,
                    LabelsRotation = 45,
                    TextSize = 12,
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
                }
            };

            RevenueChart.YAxes = new Axis[]
            {
                new Axis
                {
                    TextSize = 12,
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray),
                    Labeler = value => $"₦{value:N0}"
                }
            };
        }

        private void UpdateOrderStatusChart()
        {
            if (_analyticsData?.OrderStatusBreakdown == null) return;

            var breakdown = _analyticsData.OrderStatusBreakdown;
            
            OrderStatusChart.Series = new ISeries[]
            {
                new PieSeries<double> { Values = new[] { (double)breakdown.New }, Name = "New", Fill = new SolidColorPaint(SKColors.Orange) },
                new PieSeries<double> { Values = new[] { (double)breakdown.Accepted }, Name = "Accepted", Fill = new SolidColorPaint(SKColors.Blue) },
                new PieSeries<double> { Values = new[] { (double)breakdown.Preparing }, Name = "Preparing", Fill = new SolidColorPaint(SKColors.Purple) },
                new PieSeries<double> { Values = new[] { (double)breakdown.Ready }, Name = "Ready", Fill = new SolidColorPaint(SKColors.Yellow) },
                new PieSeries<double> { Values = new[] { (double)breakdown.Served }, Name = "Served", Fill = new SolidColorPaint(SKColors.Green) },
                new PieSeries<double> { Values = new[] { (double)breakdown.Cancelled }, Name = "Cancelled", Fill = new SolidColorPaint(SKColors.Red) }
            };
        }

        private void UpdateMonthlyChart()
        {
            if (_analyticsData?.MonthlyMetrics == null) return;

            var orderValues = _analyticsData.MonthlyMetrics.Select(m => (double)m.OrderCount).ToArray();
            var bookingValues = _analyticsData.MonthlyMetrics.Select(m => (double)m.BookingCount).ToArray();
            var revenueValues = _analyticsData.MonthlyMetrics.Select(m => (double)m.Revenue).ToArray();
            var labels = _analyticsData.MonthlyMetrics.Select(m => m.MonthDisplay).ToArray();

            MonthlyChart.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = orderValues,
                    Name = "Orders",
                    Fill = new SolidColorPaint(SKColors.Blue),
                    Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 2 }
                },
                new ColumnSeries<double>
                {
                    Values = bookingValues,
                    Name = "Bookings",
                    Fill = new SolidColorPaint(SKColors.Purple),
                    Stroke = new SolidColorPaint(SKColors.Purple) { StrokeThickness = 2 }
                },
                new LineSeries<double>
                {
                    Values = revenueValues,
                    Name = "Revenue (₦)",
                    Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 3 },
                    Fill = null,
                    GeometryStroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 2 },
                    GeometryFill = new SolidColorPaint(SKColors.White),
                    GeometrySize = 6,
                    ScalesYAt = 1
                }
            };

            MonthlyChart.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = labels,
                    LabelsRotation = 45,
                    TextSize = 12,
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
                }
            };

            MonthlyChart.YAxes = new Axis[]
            {
                new Axis
                {
                    TextSize = 12,
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray),
                    Name = "Orders/Bookings Count"
                },
                new Axis
                {
                    TextSize = 12,
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray),
                    Name = "Revenue (₦)",
                    Position = LiveChartsCore.Measure.AxisPosition.End,
                    Labeler = value => $"₦{value:N0}"
                }
            };
        }

        private void UpdatePerformanceMetrics()
        {
            if (_analyticsData?.RevenueMetrics == null) return;

            var metrics = _analyticsData.RevenueMetrics;
            
            ThisWeekRevenueText.Text = metrics.ThisWeekRevenueNaira;
            ThisMonthRevenueText.Text = metrics.ThisMonthRevenueNaira;
            ThisYearRevenueText.Text = metrics.ThisYearRevenueNaira;
            
            // Weekly Growth
            WeeklyGrowthText.Text = metrics.WeeklyGrowthDisplay;
            WeeklyGrowthText.Foreground = new SolidColorBrush(metrics.IsWeeklyGrowthPositive ? Colors.Green : Colors.Red);
            WeeklyGrowthIcon.Text = metrics.IsWeeklyGrowthPositive ? "📈" : "📉";
            
            // Monthly Growth
            MonthlyGrowthText.Text = metrics.MonthlyGrowthDisplay;
            MonthlyGrowthText.Foreground = new SolidColorBrush(metrics.IsMonthlyGrowthPositive ? Colors.Green : Colors.Red);
            MonthlyGrowthIcon.Text = metrics.IsMonthlyGrowthPositive ? "📈" : "📉";
        }

        private void UpdateTopMenuItems()
        {
            if (_analyticsData?.TopMenuItems == null) return;

            TopMenuItemsList.ItemsSource = _analyticsData.TopMenuItems;
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAnalytics();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        // Date Filter Event Handlers
        private void TodayFilterButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = AnalyticsFilterType.Today;
            SetActiveFilterButton(TodayFilterButton);
            UpdateFilterStatusText();
            LoadAnalytics();
        }

        private void WeekFilterButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = AnalyticsFilterType.ThisWeek;
            SetActiveFilterButton(WeekFilterButton);
            UpdateFilterStatusText();
            LoadAnalytics();
        }

        private void MonthFilterButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = AnalyticsFilterType.ThisMonth;
            SetActiveFilterButton(MonthFilterButton);
            UpdateFilterStatusText();
            LoadAnalytics();
        }

        private void AllTimeFilterButton_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = AnalyticsFilterType.AllTime;
            SetActiveFilterButton(AllTimeFilterButton);
            UpdateFilterStatusText();
            LoadAnalytics();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StartDatePicker.SelectedDate.HasValue && EndDatePicker.SelectedDate.HasValue)
            {
                _customStartDate = StartDatePicker.SelectedDate.Value;
                _customEndDate = EndDatePicker.SelectedDate.Value;
                
                // Ensure start date is not after end date
                if (_customStartDate > _customEndDate)
                {
                    _customEndDate = _customStartDate;
                    EndDatePicker.SelectedDate = _customEndDate;
                }
            }
        }

        private void ApplyCustomRangeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!StartDatePicker.SelectedDate.HasValue || !EndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select both start and end dates.", "Invalid Date Range", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentFilter = AnalyticsFilterType.CustomRange;
            _customStartDate = StartDatePicker.SelectedDate.Value;
            _customEndDate = EndDatePicker.SelectedDate.Value;
            
            // Reset all filter buttons to inactive
            SetActiveFilterButton(new Button()); // This will make all buttons gray
            
            UpdateFilterStatusText();
            LoadAnalytics();
        }
    }
}