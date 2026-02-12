using System;
using System.Collections.Generic;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Models
{
    public class AnalyticsData
    {
        public BusinessMetrics BusinessMetrics { get; set; } = new();
        public List<DailyMetrics> DailyMetrics { get; set; } = new();
        public List<MonthlyMetrics> MonthlyMetrics { get; set; } = new();
        public OrderStatusBreakdown OrderStatusBreakdown { get; set; } = new();
        public BookingStatusBreakdown BookingStatusBreakdown { get; set; } = new();
        public List<TopMenuItem> TopMenuItems { get; set; } = new();
        public RevenueMetrics RevenueMetrics { get; set; } = new();
    }

    public class BusinessMetrics
    {
        public int TotalOrders { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int PendingBookings { get; set; }
        public int CompletedOrders { get; set; }
        public int CompletedBookings { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal AverageBookingValue { get; set; }
        public int TodayOrders { get; set; }
        public int TodayBookings { get; set; }
        public decimal TodayRevenue { get; set; }

        // Display properties
        public string TotalRevenueNaira => CurrencyHelper.FormatNaira(TotalRevenue);
        public string AverageOrderValueNaira => CurrencyHelper.FormatNaira(AverageOrderValue);
        public string AverageBookingValueNaira => CurrencyHelper.FormatNaira(AverageBookingValue);
        public string TodayRevenueNaira => CurrencyHelper.FormatNaira(TodayRevenue);
    }

    public class DailyMetrics
    {
        public DateTime Date { get; set; }
        public int OrderCount { get; set; }
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
        public string DateDisplay => Date.ToString("MMM dd");
        public string RevenueNaira => CurrencyHelper.FormatNaira(Revenue);
    }

    public class MonthlyMetrics
    {
        public DateTime Month { get; set; }
        public int OrderCount { get; set; }
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
        public string MonthDisplay => Month.ToString("MMM yyyy");
        public string RevenueNaira => CurrencyHelper.FormatNaira(Revenue);
    }

    public class OrderStatusBreakdown
    {
        public int New { get; set; }
        public int Accepted { get; set; }
        public int Preparing { get; set; }
        public int Ready { get; set; }
        public int Served { get; set; }
        public int Cancelled { get; set; }
        
        public int Total => New + Accepted + Preparing + Ready + Served + Cancelled;
        public double NewPercentage => Total > 0 ? (double)New / Total * 100 : 0;
        public double AcceptedPercentage => Total > 0 ? (double)Accepted / Total * 100 : 0;
        public double PreparingPercentage => Total > 0 ? (double)Preparing / Total * 100 : 0;
        public double ReadyPercentage => Total > 0 ? (double)Ready / Total * 100 : 0;
        public double ServedPercentage => Total > 0 ? (double)Served / Total * 100 : 0;
        public double CancelledPercentage => Total > 0 ? (double)Cancelled / Total * 100 : 0;
    }

    public class BookingStatusBreakdown
    {
        public int Pending { get; set; }
        public int Confirmed { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        
        public int Total => Pending + Confirmed + InProgress + Completed + Cancelled;
        public double PendingPercentage => Total > 0 ? (double)Pending / Total * 100 : 0;
        public double ConfirmedPercentage => Total > 0 ? (double)Confirmed / Total * 100 : 0;
        public double InProgressPercentage => Total > 0 ? (double)InProgress / Total * 100 : 0;
        public double CompletedPercentage => Total > 0 ? (double)Completed / Total * 100 : 0;
        public double CancelledPercentage => Total > 0 ? (double)Cancelled / Total * 100 : 0;
    }

    public class TopMenuItem
    {
        public string Name { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
        public string RevenueNaira => CurrencyHelper.FormatNaira(Revenue);
    }

    public class RevenueMetrics
    {
        public decimal ThisWeekRevenue { get; set; }
        public decimal LastWeekRevenue { get; set; }
        public decimal ThisMonthRevenue { get; set; }
        public decimal LastMonthRevenue { get; set; }
        public decimal ThisYearRevenue { get; set; }
        
        public decimal WeeklyGrowth => LastWeekRevenue > 0 ? ((ThisWeekRevenue - LastWeekRevenue) / LastWeekRevenue) * 100 : 0;
        public decimal MonthlyGrowth => LastMonthRevenue > 0 ? ((ThisMonthRevenue - LastMonthRevenue) / LastMonthRevenue) * 100 : 0;
        
        public string ThisWeekRevenueNaira => CurrencyHelper.FormatNaira(ThisWeekRevenue);
        public string LastWeekRevenueNaira => CurrencyHelper.FormatNaira(LastWeekRevenue);
        public string ThisMonthRevenueNaira => CurrencyHelper.FormatNaira(ThisMonthRevenue);
        public string LastMonthRevenueNaira => CurrencyHelper.FormatNaira(LastMonthRevenue);
        public string ThisYearRevenueNaira => CurrencyHelper.FormatNaira(ThisYearRevenue);
        
        public string WeeklyGrowthDisplay => $"{WeeklyGrowth:+0.0;-0.0;0.0}%";
        public string MonthlyGrowthDisplay => $"{MonthlyGrowth:+0.0;-0.0;0.0}%";
        public bool IsWeeklyGrowthPositive => WeeklyGrowth >= 0;
        public bool IsMonthlyGrowthPositive => MonthlyGrowth >= 0;
    }
}