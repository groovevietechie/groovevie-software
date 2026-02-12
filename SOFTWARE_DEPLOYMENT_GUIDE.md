# GrooveVie Software - Menu Item Options Update Deployment Guide

## Latest Update: Menu Item Options Support ✅

### What's New in This Version
- **Menu Item Options Display**: Order details now show all selected menu item options
- **Enhanced Order Visibility**: Business owners can see customer selections like size, toppings, etc.
- **Improved Price Breakdown**: Shows base price and option prices separately
- **Better Print Receipts**: Options included in printed receipts
- **Complete Order Information**: Full details for accurate order preparation

## Deployment Steps

### 1. Database Migration (COMPLETED ✅)
The database migration has already been run and includes:
- New `order_item_options` table
- Enhanced `order_details_with_options` view
- Updated security policies
- New calculation functions

### 2. Build Location
The updated executable is located at:
```
groovevie_software\GroovevieSoftware\publish\GroovevieSoftware.exe
```

### 3. Installation on Other System

#### Option A: Copy Executable Only
1. **Copy the entire publish folder** to your target system:
   ```
   groovevie_software\GroovevieSoftware\publish\
   ```
2. **Run the executable** directly:
   ```
   GroovevieSoftware.exe
   ```

#### Option B: Create Installer Package
1. **Zip the publish folder** for easy transfer
2. **Extract on target system**
3. **Create desktop shortcut** (optional)

### 4. System Requirements
- **Windows 10/11** (64-bit)
- **Internet connection** (for Supabase database access)
- **Same database configuration** (Supabase URL and keys)

### 5. Configuration
Ensure the target system has the same database configuration:
- **Supabase URL**: Same as development system
- **Supabase Anon Key**: Same as development system
- **appsettings.json**: Copy configuration file if needed

## Verification Steps

### 1. Test Menu Item Options Display
1. **Create an order** with menu item options in the customer app
2. **Open the software app** on the new system
3. **View order details** and verify options are displayed:
   - Options shown under each menu item with bullet points
   - Option prices displayed correctly (e.g., "Extra Cheese (+₦200)")
   - Total calculations include option prices
   - Options appear in printed receipts

### 2. Test Order Management
1. **View order list** to see orders with options summary
2. **Open order details** to see full option information
3. **Print receipts** to verify options are included
4. **Verify all functionality** works as expected

## Example Display

### Order Details Window
```
Order Items:
• 2x Burger Deluxe - ₦3,200
    ◦ Extra Cheese (+₦200)
    ◦ Large Size (+₦300)
    Note: Extra crispy please

• 1x Pizza Margherita - ₦2,800
    ◦ Thin Crust
    ◦ Extra Sauce (+₦150)
```

### Print Receipt
```
ORDER RECEIPT
Order ID: 12345678
25/01/2025 14:30

Burger Deluxe                    x2
  • Extra Cheese (+₦200)
  • Large Size (+₦300)
                            ₦3,200

Pizza Margherita                 x1
  • Thin Crust
  • Extra Sauce (+₦150)
                            ₦2,800

TOTAL: ₦6,000
```

## File Structure for Deployment

```
publish/
├── GroovevieSoftware.exe           # Main executable (self-contained)
├── appsettings.json                # Configuration file
└── [other runtime files]           # .NET runtime (included)
```

## Troubleshooting

### Common Issues

#### 1. Database Connection Error
- **Check internet connection**
- **Verify Supabase credentials in appsettings.json**
- **Ensure database migration was applied**

#### 2. Options Not Displaying
- **Confirm migration `20250123_add_order_item_options.sql` was run**
- **Check if orders have associated options**
- **Verify `order_details_with_options` view exists**

#### 3. Performance Issues
- **Check system requirements**
- **Ensure adequate RAM (4GB+ recommended)**
- **Close unnecessary applications**

#### 4. Print Issues
- **Verify printer drivers are installed**
- **Test with different printer settings**
- **Check print preview before printing**

### Debug Steps
1. **Check application logs** for error messages
2. **Verify database connectivity**
3. **Test with known orders that have options**
4. **Compare with business app display**

## Version Information

### Current Version Features
- ✅ Complete order management with options
- ✅ Menu item options display in order details
- ✅ Enhanced print receipts with options
- ✅ Service booking management
- ✅ Business analytics and reporting
- ✅ Email configuration and notifications
- ✅ Real-time order updates

### Database Schema Version
- **Migration**: `20250123_add_order_item_options.sql`
- **View**: `order_details_with_options` available
- **Tables**: All menu item option tables included
- **Functions**: `calculate_order_item_total()` available

## Shared Database Architecture

### Important Notes
Since all apps (business, customer, software) share the same database:

1. **Single Migration**: Database changes affect all apps
2. **Backward Compatibility**: Older app versions may not show new features
3. **Coordinated Updates**: Consider updating all apps together
4. **Data Consistency**: All apps see the same data immediately

### Update Status
- **Business App**: ✅ Updated with menu item options support
- **Customer App**: ✅ Already supports menu item options
- **Software App**: ✅ Now updated with menu item options support

## Support

### If Issues Occur
1. **Check this deployment guide**
2. **Verify database migration status**
3. **Test with simple orders first**
4. **Compare with business app behavior**
5. **Contact development team** if problems persist

### Logs and Debugging
- **Application output**: Check console for error messages
- **Database logs**: Verify query execution
- **Network connectivity**: Ensure Supabase access
- **Print logs**: Check printer communication

## Success Indicators

### Deployment Successful When:
- ✅ App launches without errors
- ✅ Orders display with menu item options
- ✅ Option prices calculate correctly
- ✅ Print receipts include options
- ✅ Order management workflow functions
- ✅ Real-time updates work properly

## Build Information

### Build Details
- **Framework**: .NET 10.0
- **Runtime**: win-x64 (self-contained)
- **Configuration**: Release
- **Output**: Single executable file
- **Dependencies**: All included in executable

### Build Warnings (Non-Critical)
- Security warnings for BouncyCastle.Cryptography and MimeKit packages
- These are dependency warnings and don't affect functionality
- Consider updating packages in future releases

The updated software app now provides complete visibility into customer orders, including all selected menu item options, ensuring accurate order fulfillment and better customer service.