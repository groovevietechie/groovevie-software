using Supabase;
using GroovevieSoftware.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Media;
using System.Timers;

namespace GroovevieSoftware.Services
{
    public class SupabaseService
    {
        private readonly Supabase.Client _supabase;
        private bool _isInitialized = false;
        private System.Timers.Timer? _pollingTimer;
        private DateTime _lastOrderCheck = DateTime.UtcNow;
        private DateTime _lastBookingCheck = DateTime.UtcNow;
        private Guid _currentBusinessId;

        // Real-time events
        public event EventHandler<OrderDetails>? NewOrderReceived;
        public event EventHandler<ServiceBooking>? NewBookingReceived;
        public event EventHandler<OrderDetails>? OrderStatusUpdated;
        public event EventHandler<ServiceBooking>? BookingStatusUpdated;

        public SupabaseService()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            var supabaseUrl = configuration["Supabase:Url"] ?? "https://idvrnrvqvdzppvzbbtgj.supabase.co";
            var supabaseKey = configuration["Supabase:Key"] ?? "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImlkdnJucnZxdmR6cHB2emJidGdqIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjQ4MzIzMTksImV4cCI6MjA4MDQwODMxOX0.JNi8HXhzk6UP9e32p1zaFi03NSy4zKdMTyZgHP8Hcuc";

            var options = new SupabaseOptions
            {
                AutoConnectRealtime = true
            };

            _supabase = new Supabase.Client(supabaseUrl, supabaseKey, options);
        }

        private async Task EnsureInitializedAsync()
        {
            if (!_isInitialized)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("Initializing Supabase client...");
                    await _supabase.InitializeAsync();
                    _isInitialized = true;
                    System.Diagnostics.Debug.WriteLine("Supabase client initialized successfully");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to initialize Supabase client: {ex.Message}");
                    throw new Exception($"Failed to connect to database: {ex.Message}", ex);
                }
            }
        }

        public async Task SetupRealtimeSubscriptions(Guid businessId)
        {
            try
            {
                await EnsureInitializedAsync();
                _currentBusinessId = businessId;

                // Setup polling timer for real-time-like updates
                _pollingTimer = new System.Timers.Timer(3000); // Check every 3 seconds
                _pollingTimer.Elapsed += async (sender, e) => await CheckForUpdates();
                _pollingTimer.AutoReset = true;
                _pollingTimer.Start();

                System.Diagnostics.Debug.WriteLine($"Polling-based real-time updates active for business: {businessId}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Real-time setup error: {ex.Message}");
            }
        }

        private async Task CheckForUpdates()
        {
            try
            {
                await CheckForNewOrders();
                await CheckForNewBookings();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update check error: {ex.Message}");
            }
        }

        private async Task CheckForNewOrders()
        {
            try
            {
                var currentCheck = DateTime.UtcNow;
                var newOrders = await _supabase
                    .From<OrderDetails>()
                    .Where(x => x.BusinessId == _currentBusinessId && x.CreatedAt > _lastOrderCheck)
                    .Order(x => x.CreatedAt, Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                foreach (var order in newOrders.Models)
                {
                    PlayNotificationSound();
                    NewOrderReceived?.Invoke(this, order);
                }

                // Always update the timestamp to prevent checking the same time range repeatedly
                _lastOrderCheck = currentCheck;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Order check error: {ex.Message}");
            }
        }

        private async Task CheckForNewBookings()
        {
            try
            {
                var currentCheck = DateTime.UtcNow;
                var newBookings = await _supabase
                    .From<ServiceBooking>()
                    .Where(x => x.BusinessId == _currentBusinessId && x.CreatedAt > _lastBookingCheck)
                    .Order(x => x.CreatedAt, Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                foreach (var booking in newBookings.Models)
                {
                    PlayNotificationSound();
                    NewBookingReceived?.Invoke(this, booking);
                }

                // Always update the timestamp to prevent checking the same time range repeatedly
                _lastBookingCheck = currentCheck;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Booking check error: {ex.Message}");
            }
        }

        public async Task DisconnectRealtime()
        {
            try
            {
                _pollingTimer?.Stop();
                _pollingTimer?.Dispose();
                _pollingTimer = null;
                System.Diagnostics.Debug.WriteLine("Polling timer stopped");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Disconnect error: {ex.Message}");
            }
        }

        private void PlayNotificationSound()
        {
            try
            {
                // Play system notification sound
                SystemSounds.Asterisk.Play();
            }
            catch
            {
                // Ignore sound errors
            }
        }

        public async Task<bool> TestConnection()
        {
            try
            {
                await EnsureInitializedAsync();
                
                // Try a simple query to test the connection
                var response = await _supabase
                    .From<Business>()
                    .Select("id")
                    .Limit(1)
                    .Get();
                
                System.Diagnostics.Debug.WriteLine($"Connection test successful. Response count: {response.Models.Count}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection test failed: {ex.Message}");
                return false;
            }
        }

        public async Task<Business?> GetBusinessByAccessCode(string accessCode)
        {
            try
            {
                await EnsureInitializedAsync();
                
                // Clean and normalize the access code
                string normalizedCode = accessCode?.Trim()?.ToLowerInvariant() ?? string.Empty;
                
                if (string.IsNullOrEmpty(normalizedCode))
                {
                    System.Diagnostics.Debug.WriteLine("Access code is null or empty");
                    return null;
                }

                System.Diagnostics.Debug.WriteLine($"Searching for business with slug: '{normalizedCode}'");

                // Search for ALL businesses first to see what we have
                var allBusinessesResponse = await _supabase
                    .From<Business>()
                    .Get();

                System.Diagnostics.Debug.WriteLine($"Total businesses in database: {allBusinessesResponse.Models.Count}");
                
                foreach (var b in allBusinessesResponse.Models)
                {
                    System.Diagnostics.Debug.WriteLine($"Business: {b.Name}, Slug: '{b.Slug}', Active: {b.IsActive}");
                }

                // Now search for active businesses only
                var response = await _supabase
                    .From<Business>()
                    .Where(x => x.IsActive == true)
                    .Get();

                System.Diagnostics.Debug.WriteLine($"Found {response.Models.Count} active businesses");

                // Find matching business with case-insensitive comparison
                var business = response.Models.FirstOrDefault(b => 
                    !string.IsNullOrEmpty(b.Slug) && 
                    string.Equals(b.Slug.Trim(), normalizedCode, StringComparison.OrdinalIgnoreCase));

                if (business != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Found matching business: {business.Name} (ID: {business.Id})");
                    return business;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"No business found with slug: '{normalizedCode}'");
                    // Try a direct slug match without case sensitivity
                    var directMatch = response.Models.FirstOrDefault(b => b.Slug == normalizedCode);
                    if (directMatch != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Found direct match: {directMatch.Name}");
                        return directMatch;
                    }
                    
                    // Try original case
                    var originalMatch = response.Models.FirstOrDefault(b => b.Slug == accessCode?.Trim());
                    if (originalMatch != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Found original case match: {originalMatch.Name}");
                        return originalMatch;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetBusinessByAccessCode: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                throw; // Re-throw to let the calling method handle it properly
            }
        }

        public async Task<List<OrderDetails>> GetOrdersByBusinessId(Guid businessId)
        {
            try
            {
                await EnsureInitializedAsync();
                
                var response = await _supabase
                    .From<OrderDetails>()
                    .Where(x => x.BusinessId == businessId)
                    .Order(x => x.CreatedAt, Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                return response.Models;
            }
            catch (Exception)
            {
                return new List<OrderDetails>();
            }
        }

        public async Task<List<ServiceBooking>> GetServiceBookingsByBusinessId(Guid businessId)
        {
            try
            {
                await EnsureInitializedAsync();
                
                var response = await _supabase
                    .From<ServiceBooking>()
                    .Where(x => x.BusinessId == businessId)
                    .Order(x => x.CreatedAt, Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                return response.Models;
            }
            catch (Exception)
            {
                return new List<ServiceBooking>();
            }
        }

        public async Task<bool> UpdateOrderStatus(Guid orderId, string status)
        {
            try
            {
                await EnsureInitializedAsync();
                
                await _supabase
                    .From<Order>()
                    .Where(x => x.Id == orderId)
                    .Set(x => x.Status, status)
                    .Update();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateServiceBookingStatus(Guid bookingId, string status)
        {
            try
            {
                await EnsureInitializedAsync();
                
                await _supabase
                    .From<ServiceBooking>()
                    .Where(x => x.Id == bookingId)
                    .Set(x => x.Status, status)
                    .Update();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<AnalyticsData> GetAnalyticsData(Guid businessId)
        {
            try
            {
                await EnsureInitializedAsync();
                
                var orders = await GetOrdersByBusinessId(businessId);
                var bookings = await GetServiceBookingsByBusinessId(businessId);
                
                var analyticsData = new AnalyticsData();
                
                // Calculate business metrics
                analyticsData.BusinessMetrics = CalculateBusinessMetrics(orders, bookings);
                
                // Calculate daily metrics for the last 30 days
                analyticsData.DailyMetrics = CalculateDailyMetrics(orders, bookings);
                
                // Calculate monthly metrics for the last 12 months
                analyticsData.MonthlyMetrics = CalculateMonthlyMetrics(orders, bookings);
                
                // Calculate status breakdowns
                analyticsData.OrderStatusBreakdown = CalculateOrderStatusBreakdown(orders);
                analyticsData.BookingStatusBreakdown = CalculateBookingStatusBreakdown(bookings);
                
                // Calculate top menu items (this would need order items data)
                analyticsData.TopMenuItems = CalculateTopMenuItems(orders);
                
                // Calculate revenue metrics
                analyticsData.RevenueMetrics = CalculateRevenueMetrics(orders, bookings);
                
                return analyticsData;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Analytics error: {ex.Message}");
                return new AnalyticsData();
            }
        }

        public async Task<AnalyticsData> GetAnalyticsDataForDateRange(Guid businessId, DateTime startDate, DateTime endDate)
        {
            try
            {
                await EnsureInitializedAsync();
                
                var orders = await GetOrdersByBusinessId(businessId);
                var bookings = await GetServiceBookingsByBusinessId(businessId);
                
                // Filter data by date range
                var filteredOrders = orders.Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate).ToList();
                var filteredBookings = bookings.Where(b => b.CreatedAt >= startDate && b.CreatedAt <= endDate).ToList();
                
                var analyticsData = new AnalyticsData();
                
                // Calculate business metrics for filtered data
                analyticsData.BusinessMetrics = CalculateBusinessMetricsForDateRange(filteredOrders, filteredBookings, startDate, endDate);
                
                // Calculate daily metrics for the date range
                analyticsData.DailyMetrics = CalculateDailyMetricsForDateRange(filteredOrders, filteredBookings, startDate, endDate);
                
                // Calculate monthly metrics for the date range
                analyticsData.MonthlyMetrics = CalculateMonthlyMetricsForDateRange(filteredOrders, filteredBookings, startDate, endDate);
                
                // Calculate status breakdowns
                analyticsData.OrderStatusBreakdown = CalculateOrderStatusBreakdown(filteredOrders);
                analyticsData.BookingStatusBreakdown = CalculateBookingStatusBreakdown(filteredBookings);
                
                // Calculate top menu items
                analyticsData.TopMenuItems = CalculateTopMenuItems(filteredOrders);
                
                // Calculate revenue metrics for the date range
                analyticsData.RevenueMetrics = CalculateRevenueMetricsForDateRange(filteredOrders, filteredBookings, startDate, endDate);
                
                return analyticsData;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Analytics error: {ex.Message}");
                return new AnalyticsData();
            }
        }

        private BusinessMetrics CalculateBusinessMetrics(List<OrderDetails> orders, List<ServiceBooking> bookings)
        {
            var today = DateTime.Today;
            var todayOrders = orders.Where(o => o.CreatedAt.Date == today).ToList();
            var todayBookings = bookings.Where(b => b.CreatedAt.Date == today).ToList();
            
            return new BusinessMetrics
            {
                TotalOrders = orders.Count,
                TotalBookings = bookings.Count,
                TotalRevenue = orders.Sum(o => o.TotalAmount) + bookings.Sum(b => b.TotalAmount),
                PendingOrders = orders.Count(o => o.Status == "new" || o.Status == "accepted" || o.Status == "preparing"),
                PendingBookings = bookings.Count(b => b.Status == "pending" || b.Status == "confirmed"),
                CompletedOrders = orders.Count(o => o.Status == "served"),
                CompletedBookings = bookings.Count(b => b.Status == "completed"),
                AverageOrderValue = orders.Count > 0 ? orders.Average(o => o.TotalAmount) : 0,
                AverageBookingValue = bookings.Count > 0 ? bookings.Average(b => b.TotalAmount) : 0,
                TodayOrders = todayOrders.Count,
                TodayBookings = todayBookings.Count,
                TodayRevenue = todayOrders.Sum(o => o.TotalAmount) + todayBookings.Sum(b => b.TotalAmount)
            };
        }

        private BusinessMetrics CalculateBusinessMetricsForDateRange(List<OrderDetails> orders, List<ServiceBooking> bookings, DateTime startDate, DateTime endDate)
        {
            var today = DateTime.Today;
            var todayOrders = orders.Where(o => o.CreatedAt.Date == today).ToList();
            var todayBookings = bookings.Where(b => b.CreatedAt.Date == today).ToList();
            
            return new BusinessMetrics
            {
                TotalOrders = orders.Count,
                TotalBookings = bookings.Count,
                TotalRevenue = orders.Sum(o => o.TotalAmount) + bookings.Sum(b => b.TotalAmount),
                PendingOrders = orders.Count(o => o.Status == "new" || o.Status == "accepted" || o.Status == "preparing"),
                PendingBookings = bookings.Count(b => b.Status == "pending" || b.Status == "confirmed"),
                CompletedOrders = orders.Count(o => o.Status == "served"),
                CompletedBookings = bookings.Count(b => b.Status == "completed"),
                AverageOrderValue = orders.Count > 0 ? orders.Average(o => o.TotalAmount) : 0,
                AverageBookingValue = bookings.Count > 0 ? bookings.Average(b => b.TotalAmount) : 0,
                TodayOrders = todayOrders.Count,
                TodayBookings = todayBookings.Count,
                TodayRevenue = todayOrders.Sum(o => o.TotalAmount) + todayBookings.Sum(b => b.TotalAmount)
            };
        }

        private List<DailyMetrics> CalculateDailyMetrics(List<OrderDetails> orders, List<ServiceBooking> bookings)
        {
            var dailyMetrics = new List<DailyMetrics>();
            var startDate = DateTime.Today.AddDays(-29); // Last 30 days
            
            for (int i = 0; i < 30; i++)
            {
                var date = startDate.AddDays(i);
                var dayOrders = orders.Where(o => o.CreatedAt.Date == date).ToList();
                var dayBookings = bookings.Where(b => b.CreatedAt.Date == date).ToList();
                
                dailyMetrics.Add(new DailyMetrics
                {
                    Date = date,
                    OrderCount = dayOrders.Count,
                    BookingCount = dayBookings.Count,
                    Revenue = dayOrders.Sum(o => o.TotalAmount) + dayBookings.Sum(b => b.TotalAmount)
                });
            }
            
            return dailyMetrics;
        }

        private List<DailyMetrics> CalculateDailyMetricsForDateRange(List<OrderDetails> orders, List<ServiceBooking> bookings, DateTime startDate, DateTime endDate)
        {
            var dailyMetrics = new List<DailyMetrics>();
            var currentDate = startDate.Date;
            var endDateOnly = endDate.Date;
            
            while (currentDate <= endDateOnly)
            {
                var dayOrders = orders.Where(o => o.CreatedAt.Date == currentDate).ToList();
                var dayBookings = bookings.Where(b => b.CreatedAt.Date == currentDate).ToList();
                
                dailyMetrics.Add(new DailyMetrics
                {
                    Date = currentDate,
                    OrderCount = dayOrders.Count,
                    BookingCount = dayBookings.Count,
                    Revenue = dayOrders.Sum(o => o.TotalAmount) + dayBookings.Sum(b => b.TotalAmount)
                });
                
                currentDate = currentDate.AddDays(1);
            }
            
            return dailyMetrics;
        }

        private List<MonthlyMetrics> CalculateMonthlyMetrics(List<OrderDetails> orders, List<ServiceBooking> bookings)
        {
            var monthlyMetrics = new List<MonthlyMetrics>();
            var startMonth = DateTime.Today.AddMonths(-11).Date; // Last 12 months
            
            for (int i = 0; i < 12; i++)
            {
                var month = startMonth.AddMonths(i);
                var monthStart = new DateTime(month.Year, month.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                
                var monthOrders = orders.Where(o => o.CreatedAt.Date >= monthStart && o.CreatedAt.Date <= monthEnd).ToList();
                var monthBookings = bookings.Where(b => b.CreatedAt.Date >= monthStart && b.CreatedAt.Date <= monthEnd).ToList();
                
                monthlyMetrics.Add(new MonthlyMetrics
                {
                    Month = monthStart,
                    OrderCount = monthOrders.Count,
                    BookingCount = monthBookings.Count,
                    Revenue = monthOrders.Sum(o => o.TotalAmount) + monthBookings.Sum(b => b.TotalAmount)
                });
            }
            
            return monthlyMetrics;
        }

        private List<MonthlyMetrics> CalculateMonthlyMetricsForDateRange(List<OrderDetails> orders, List<ServiceBooking> bookings, DateTime startDate, DateTime endDate)
        {
            var monthlyMetrics = new List<MonthlyMetrics>();
            var currentMonth = new DateTime(startDate.Year, startDate.Month, 1);
            var endMonth = new DateTime(endDate.Year, endDate.Month, 1);
            
            while (currentMonth <= endMonth)
            {
                var monthStart = currentMonth;
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                
                // Adjust for the actual date range
                var actualStart = monthStart < startDate.Date ? startDate.Date : monthStart;
                var actualEnd = monthEnd > endDate.Date ? endDate.Date : monthEnd;
                
                var monthOrders = orders.Where(o => o.CreatedAt.Date >= actualStart && o.CreatedAt.Date <= actualEnd).ToList();
                var monthBookings = bookings.Where(b => b.CreatedAt.Date >= actualStart && b.CreatedAt.Date <= actualEnd).ToList();
                
                monthlyMetrics.Add(new MonthlyMetrics
                {
                    Month = currentMonth,
                    OrderCount = monthOrders.Count,
                    BookingCount = monthBookings.Count,
                    Revenue = monthOrders.Sum(o => o.TotalAmount) + monthBookings.Sum(b => b.TotalAmount)
                });
                
                currentMonth = currentMonth.AddMonths(1);
            }
            
            return monthlyMetrics;
        }

        private OrderStatusBreakdown CalculateOrderStatusBreakdown(List<OrderDetails> orders)
        {
            return new OrderStatusBreakdown
            {
                New = orders.Count(o => o.Status == "new"),
                Accepted = orders.Count(o => o.Status == "accepted"),
                Preparing = orders.Count(o => o.Status == "preparing"),
                Ready = orders.Count(o => o.Status == "ready"),
                Served = orders.Count(o => o.Status == "served"),
                Cancelled = orders.Count(o => o.Status == "cancelled")
            };
        }

        private BookingStatusBreakdown CalculateBookingStatusBreakdown(List<ServiceBooking> bookings)
        {
            return new BookingStatusBreakdown
            {
                Pending = bookings.Count(b => b.Status == "pending"),
                Confirmed = bookings.Count(b => b.Status == "confirmed"),
                InProgress = bookings.Count(b => b.Status == "inProgress"),
                Completed = bookings.Count(b => b.Status == "completed"),
                Cancelled = bookings.Count(b => b.Status == "cancelled")
            };
        }

        private List<TopMenuItem> CalculateTopMenuItems(List<OrderDetails> orders)
        {
            var itemCounts = new Dictionary<string, (int count, decimal revenue)>();
            
            foreach (var order in orders)
            {
                var items = order.OrderItemDetails;
                foreach (var item in items)
                {
                    if (itemCounts.ContainsKey(item.MenuItemName))
                    {
                        itemCounts[item.MenuItemName] = (
                            itemCounts[item.MenuItemName].count + item.Quantity,
                            itemCounts[item.MenuItemName].revenue + item.TotalPrice
                        );
                    }
                    else
                    {
                        itemCounts[item.MenuItemName] = (item.Quantity, item.TotalPrice);
                    }
                }
            }
            
            return itemCounts
                .OrderByDescending(x => x.Value.count)
                .Take(10)
                .Select(x => new TopMenuItem
                {
                    Name = x.Key,
                    OrderCount = x.Value.count,
                    Revenue = x.Value.revenue
                })
                .ToList();
        }

        private RevenueMetrics CalculateRevenueMetrics(List<OrderDetails> orders, List<ServiceBooking> bookings)
        {
            var today = DateTime.Today;
            var thisWeekStart = today.AddDays(-(int)today.DayOfWeek);
            var lastWeekStart = thisWeekStart.AddDays(-7);
            var thisMonthStart = new DateTime(today.Year, today.Month, 1);
            var lastMonthStart = thisMonthStart.AddMonths(-1);
            var thisYearStart = new DateTime(today.Year, 1, 1);
            
            var allRevenue = orders.Select(o => new { Date = o.CreatedAt.Date, Amount = o.TotalAmount })
                .Concat(bookings.Select(b => new { Date = b.CreatedAt.Date, Amount = b.TotalAmount }))
                .ToList();
            
            return new RevenueMetrics
            {
                ThisWeekRevenue = allRevenue.Where(r => r.Date >= thisWeekStart && r.Date < thisWeekStart.AddDays(7)).Sum(r => r.Amount),
                LastWeekRevenue = allRevenue.Where(r => r.Date >= lastWeekStart && r.Date < thisWeekStart).Sum(r => r.Amount),
                ThisMonthRevenue = allRevenue.Where(r => r.Date >= thisMonthStart).Sum(r => r.Amount),
                LastMonthRevenue = allRevenue.Where(r => r.Date >= lastMonthStart && r.Date < thisMonthStart).Sum(r => r.Amount),
                ThisYearRevenue = allRevenue.Where(r => r.Date >= thisYearStart).Sum(r => r.Amount)
            };
        }

        private RevenueMetrics CalculateRevenueMetricsForDateRange(List<OrderDetails> orders, List<ServiceBooking> bookings, DateTime startDate, DateTime endDate)
        {
            var allRevenue = orders.Select(o => new { Date = o.CreatedAt.Date, Amount = o.TotalAmount })
                .Concat(bookings.Select(b => new { Date = b.CreatedAt.Date, Amount = b.TotalAmount }))
                .ToList();
            
            var totalRevenue = allRevenue.Sum(r => r.Amount);
            
            // For date range, we'll show the total revenue and some basic comparisons
            var today = DateTime.Today;
            var thisWeekStart = today.AddDays(-(int)today.DayOfWeek);
            var thisMonthStart = new DateTime(today.Year, today.Month, 1);
            var thisYearStart = new DateTime(today.Year, 1, 1);
            
            return new RevenueMetrics
            {
                ThisWeekRevenue = allRevenue.Where(r => r.Date >= thisWeekStart && r.Date <= today).Sum(r => r.Amount),
                LastWeekRevenue = 0, // Not applicable for custom range
                ThisMonthRevenue = allRevenue.Where(r => r.Date >= thisMonthStart && r.Date <= today).Sum(r => r.Amount),
                LastMonthRevenue = 0, // Not applicable for custom range
                ThisYearRevenue = totalRevenue
            };
        }
    }
}