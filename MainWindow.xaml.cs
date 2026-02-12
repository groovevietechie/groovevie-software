using System.Windows;
using GroovevieSoftware.Views;
using GroovevieSoftware.Models;

namespace GroovevieSoftware;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private Business? _currentBusiness;

    public MainWindow()
    {
        InitializeComponent();
        ShowLandingPage();
    }

    private void ShowLandingPage()
    {
        var landingPage = new LandingPage();
        landingPage.BusinessConnected += OnBusinessConnected;
        MainContent.Content = landingPage;
    }

    private void OnBusinessConnected(object? sender, Business business)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"OnBusinessConnected called with business: {business?.Name ?? "null"}");
            
            if (business == null)
            {
                System.Diagnostics.Debug.WriteLine("Error: Business parameter is null in OnBusinessConnected");
                MessageBox.Show("Failed to load dashboard: Business information is missing.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            _currentBusiness = business;
            System.Diagnostics.Debug.WriteLine($"Business connected: {business.Name} (ID: {business.Id})");
            System.Diagnostics.Debug.WriteLine($"Business properties - Name: '{business.Name}', Slug: '{business.Slug}', LogoUrl: '{business.LogoUrl}', IsActive: {business.IsActive}");
            
            ShowDashboard();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in OnBusinessConnected: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            MessageBox.Show($"Failed to load dashboard: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowDashboard()
    {
        if (_currentBusiness == null) 
        {
            System.Diagnostics.Debug.WriteLine("Cannot show dashboard: _currentBusiness is null");
            MessageBox.Show("Failed to create dashboard: Business information is missing.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        
        try
        {
            System.Diagnostics.Debug.WriteLine($"Creating dashboard for business: {_currentBusiness.Name} (ID: {_currentBusiness.Id})");
            
            // Validate business object has required properties
            if (string.IsNullOrEmpty(_currentBusiness.Name))
            {
                System.Diagnostics.Debug.WriteLine("Warning: Business name is null or empty");
            }
            
            var dashboard = new Dashboard(_currentBusiness);
            dashboard.AnalyticsRequested += OnAnalyticsRequested;
            dashboard.LogoutRequested += OnLogoutRequested;
            MainContent.Content = dashboard;
            System.Diagnostics.Debug.WriteLine("Dashboard created and set successfully");
        }
        catch (ArgumentNullException ex)
        {
            System.Diagnostics.Debug.WriteLine($"ArgumentNullException in ShowDashboard: {ex.Message}");
            MessageBox.Show($"Failed to create dashboard: Missing required business information.\n\nDetails: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in ShowDashboard: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            
            string userMessage = "Failed to create dashboard: ";
            if (ex.Message.Contains("Object reference not set"))
            {
                userMessage += "A required component could not be initialized. Please try reconnecting.";
            }
            else if (ex.Message.Contains("network") || ex.Message.Contains("connection"))
            {
                userMessage += "Network connection issue. Please check your internet connection and try again.";
            }
            else
            {
                userMessage += $"Unexpected error occurred.\n\nDetails: {ex.Message}";
            }
            
            MessageBox.Show(userMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OnAnalyticsRequested(object? sender, EventArgs e)
    {
        if (_currentBusiness == null) return;
        
        var analytics = new Analytics(_currentBusiness);
        analytics.BackRequested += OnBackToDashboard;
        MainContent.Content = analytics;
    }

    private void OnBackToDashboard(object? sender, EventArgs e)
    {
        ShowDashboard();
    }

    private void OnLogoutRequested(object? sender, EventArgs e)
    {
        _currentBusiness = null;
        ShowLandingPage();
    }
}