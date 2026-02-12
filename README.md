# Groovevie Software

A WPF desktop application for managing business orders and service bookings through Supabase integration.

## Features

- **Professional Branding**: Custom favicon and logo integration throughout the application
- **Informative Landing Page**: Comprehensive introduction with feature highlights and benefits
- **Business Connection**: Secure access using unique business access codes
- **Order Management**: View and update order statuses (new, accepted, preparing, ready, served, cancelled)
- **Item Name Display**: Orders now include item names for better order identification and management
- **Booking Management**: Manage service bookings (pending, confirmed, inProgress, completed, cancelled)
- **Comprehensive Analytics**: Professional analytics dashboard with charts, KPIs, and performance metrics
- **Real-time Updates**: Automatic synchronization with Supabase backend

## Getting Started

### Prerequisites

- .NET 10.0 or later
- Windows operating system
- Active Supabase project with the required database tables

### Running the Application

1. Clone or download the project
2. Open a terminal in the project directory
3. Run the following commands:

```bash
dotnet restore
dotnet build
dotnet run
```

### Configuration

The application uses `appsettings.json` for configuration. You can modify the Supabase connection settings:

```json
{
  "Supabase": {
    "Url": "your-supabase-url",
    "Key": "your-supabase-anon-key"
  }
}
```

### Usage

1. **Landing Page**: 
   - View comprehensive information about Groovevie Software features and benefits
   - Learn about the system capabilities through the informative introduction
   - Enter your unique business access code to connect securely
2. **Dashboard**: View and manage orders and bookings in separate tabs
3. **Analytics**: Click the Analytics button to view business metrics with professional charts
4. **Logout**: Use the Logout button to return to the landing page

### Branding & Assets

The application includes professional branding elements:
- **Custom Favicon**: `Assets/fav.ico` - appears in window title bar and taskbar
- **Application Logo**: `Assets/logo.jpg` - used throughout the interface
- **Consistent Branding**: Logo appears in landing page, dashboard, and as fallback for business logos

### Security

Each business has a unique access code (stored in the `slug` field) that must be entered to access their data. This ensures:
- Only authorized users can access business information
- No visibility into other businesses' data
- Secure, private connections for each business

## Architecture

- **Models**: Business entities (Business, Order, ServiceBooking)
- **Services**: SupabaseService for database operations
- **Views**: WPF UserControls for different screens
- **Error Handling**: Comprehensive exception handling with user-friendly messages

## Database Schema

The application expects the following Supabase tables and views:

### Tables:
- `businesses`: Business information
- `orders`: Main order records with customer and payment information
- `order_items`: Individual items within each order (references menu_items)
- `menu_items`: Available menu items for each business
- `service_bookings`: Service bookings and reservations

### Views:
- `order_details`: Aggregated view that joins orders with their items and menu item names

### Analytics Dashboard

The application now features a comprehensive analytics dashboard that provides:

#### Key Performance Indicators (KPIs):
- Total Revenue with Naira formatting
- Total Orders and Bookings count
- Average Order Value
- Pending vs Completed metrics
- Today's performance metrics

#### Interactive Charts:
- **Revenue Trend Chart**: 30-day revenue visualization with line chart
- **Order Status Breakdown**: Pie chart showing distribution of order statuses
- **Monthly Overview**: Combined chart showing orders, bookings, and revenue trends over 12 months

#### Performance Metrics:
- Weekly and Monthly revenue growth with trend indicators
- Year-to-date revenue tracking
- Growth percentage calculations with visual indicators

#### Top Menu Items Analysis:
- Most ordered items with quantity and revenue data
- Performance ranking of menu items

#### Data-Driven Insights:
- All analytics are calculated from real database data
- Automatic refresh functionality
- Professional charts using LiveCharts library
- Responsive design with loading states

## Error Handling

The application includes:
- Global exception handling
- Network error recovery
- User-friendly error messages
- Graceful degradation when services are unavailable

## Development

Built with:
- .NET 10.0
- WPF (Windows Presentation Foundation)
- Supabase .NET SDK
- Microsoft.Extensions.Configuration
- LiveChartsCore.SkiaSharpView.WPF for professional charts and data visualization