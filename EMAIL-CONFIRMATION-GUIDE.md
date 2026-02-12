# 📧 Email Confirmation Feature Guide

## Overview

The Send Confirmation feature allows you to automatically send professional booking confirmation emails to your customers. When a booking is received, you can click the "Send Confirmation" button to send a beautifully formatted email with all booking details.

## ✨ Features

### Professional Email Templates
- **HTML Email**: Rich, responsive email design with company branding
- **Plain Text Fallback**: Ensures compatibility with all email clients
- **Professional Styling**: Clean, modern design with proper formatting
- **Company Branding**: Includes your business name and contact information

### Comprehensive Booking Information
- Customer details (name, phone, email)
- Service type and booking details
- Event date and participant count
- Total amount in Nigerian Naira
- Booking ID for reference
- Status confirmation

### Smart Validation
- Checks if customer email is provided
- Validates email configuration before sending
- Provides clear error messages for troubleshooting
- Confirmation dialog before sending

## 🚀 How to Use

### Step 1: Configure Email Settings

1. **Open Email Configuration**
   - In the Dashboard, click the "📧 Email Setup" button in the top-right corner
   - This opens the Email Configuration window

2. **Enter Your Email Settings**
   - **SMTP Server**: Usually `smtp.gmail.com` for Gmail
   - **SMTP Port**: Usually `587` for most providers
   - **Sender Email**: Your business email address
   - **Sender Name**: Your business name (e.g., "Groovevie Software")
   - **App Password**: Your email app password (see setup instructions below)
   - **Enable SSL**: Keep checked for security

3. **Test Your Configuration**
   - Click "Test Email" to send a test confirmation to your own email
   - Check your inbox (and spam folder) to verify it works
   - If successful, click "Save Configuration"

### Step 2: Send Booking Confirmations

1. **View Booking Details**
   - In the Dashboard, find the booking you want to confirm
   - Click the "👁️" (View Details) button next to the booking

2. **Send Confirmation**
   - In the Booking Details window, click "Send Confirmation"
   - Review the confirmation dialog showing customer details
   - Click "Yes" to send the email

3. **Confirmation**
   - The system will show a success message when the email is sent
   - The customer will receive a professional confirmation email

## 📋 Email Setup Instructions

### For Gmail Users

1. **Enable 2-Factor Authentication**
   - Go to your Google Account settings
   - Navigate to Security → 2-Step Verification
   - Enable 2-factor authentication if not already enabled

2. **Generate App Password**
   - Go to Google Account Settings → Security
   - Click on "App passwords" (under 2-Step Verification)
   - Select "Mail" as the app type
   - Generate a 16-character app password
   - Use this password in the Email Configuration (NOT your regular Gmail password)

3. **Configuration Settings**
   ```
   SMTP Server: smtp.gmail.com
   SMTP Port: 587
   Sender Email: your-business-email@gmail.com
   Sender Name: Your Business Name
   App Password: [16-character app password]
   Enable SSL: ✓ Checked
   ```

### For Other Email Providers

#### Microsoft Outlook/Hotmail
```
SMTP Server: smtp-mail.outlook.com
SMTP Port: 587
Enable SSL: ✓ Checked
```

#### Yahoo Mail
```
SMTP Server: smtp.mail.yahoo.com
SMTP Port: 587
Enable SSL: ✓ Checked
```

#### Custom SMTP
Contact your email provider for specific SMTP settings.

## 📧 Email Template Preview

### Subject Line
```
Booking Confirmation - [Service Type]
```

### Email Content Includes
- **Header**: Professional greeting with company branding
- **Booking Information**: Complete booking details in a clean table format
- **Customer Information**: Name, phone, and email confirmation
- **Total Amount**: Prominently displayed in Nigerian Naira
- **Contact Information**: Your business contact details for support
- **Footer**: Professional footer with company information

### Sample Email Structure
```
🎉 Booking Confirmation
Thank you for choosing Groovevie Software!

Dear [Customer Name],

We're excited to confirm your booking! Here are the details:

📅 Booking Information
- Booking ID: [Unique ID]
- Service Type: [Room/Party Booking]
- Event Date: [Date]
- Participants: [Number]
- Status: CONFIRMED

👤 Customer Information
- Name: [Customer Name]
- Phone: [Phone Number]
- Email: [Email Address]

💰 Total Amount: ₦[Amount]

📞 Need Help?
Phone: +234 (0) 123 456 7890
Email: support@grooveviesoftware.com

Best regards,
The Groovevie Software Team
```

## 🔧 Troubleshooting

### Common Issues and Solutions

#### "Email configuration is incomplete"
- **Solution**: Ensure all email settings are filled in the Email Configuration window
- Check that SMTP server, port, sender email, and password are all provided

#### "Failed to send confirmation email"
- **Solution**: 
  1. Verify your internet connection
  2. Check email settings are correct
  3. Ensure app password is valid (not expired)
  4. Try the "Test Email" function first

#### "Customer email is required"
- **Solution**: The booking must have a customer email address to send confirmation
- Update the booking with the customer's email address

#### "Access denied" or "Authentication failed"
- **Solution**:
  1. For Gmail: Ensure you're using an App Password, not your regular password
  2. Verify 2-factor authentication is enabled
  3. Check that the email address and password are correct

#### Email goes to spam folder
- **Solution**:
  1. Ask customers to check their spam/junk folder
  2. Add your business email to their contacts
  3. Consider using a professional email domain instead of Gmail

## 🛡️ Security Considerations

### Email Credentials Storage
- Email credentials are stored locally in `appsettings.json`
- Keep this file secure and never share it
- Use app passwords instead of regular passwords when possible

### Data Privacy
- Only booking-related information is included in emails
- No sensitive business data is transmitted
- Emails are sent directly from your configured email account

### Best Practices
- Use a dedicated business email account for sending confirmations
- Regularly update app passwords for security
- Monitor email sending for any unusual activity
- Keep email configuration information confidential

## 📈 Benefits

### For Your Business
- **Professional Image**: Automated, branded confirmation emails
- **Reduced Manual Work**: No need to manually send confirmations
- **Better Customer Service**: Immediate confirmation improves customer experience
- **Record Keeping**: Email confirmations serve as documentation

### For Your Customers
- **Instant Confirmation**: Immediate booking confirmation
- **Complete Information**: All booking details in one place
- **Professional Communication**: Well-formatted, branded emails
- **Easy Reference**: Booking ID and contact information for future reference

## 🔄 Future Enhancements

The email system is designed to be extensible. Future updates may include:
- Status update notifications (when booking status changes)
- Reminder emails before event dates
- Custom email templates
- Bulk email capabilities
- Email analytics and tracking

## 📞 Support

If you need help setting up email confirmations:

1. **Check this guide first** for common solutions
2. **Test your email configuration** using the built-in test function
3. **Verify your email provider settings** with their documentation
4. **Contact support** if issues persist

---

**© 2025 TechTasker Solutions. All rights reserved.**

*This feature is included in Groovevie Software v1.0.0 and later.*