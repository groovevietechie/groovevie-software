using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using GroovevieSoftware.Models;

namespace GroovevieSoftware.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendBookingConfirmationAsync(ServiceBooking booking)
        {
            try
            {
                if (string.IsNullOrEmpty(booking.CustomerEmail))
                {
                    throw new ArgumentException("Customer email is required to send confirmation.");
                }

                var emailConfig = _configuration.GetSection("Email");
                var smtpServer = emailConfig["SmtpServer"];
                var smtpPort = int.Parse(emailConfig["SmtpPort"] ?? "587");
                var senderEmail = emailConfig["SenderEmail"];
                var senderName = emailConfig["SenderName"];
                var senderPassword = emailConfig["SenderPassword"];
                var enableSsl = bool.Parse(emailConfig["EnableSsl"] ?? "true");

                if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(senderPassword))
                {
                    throw new InvalidOperationException("Email configuration is incomplete. Please configure sender email and password.");
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(senderName, senderEmail));
                message.To.Add(new MailboxAddress(booking.CustomerName, booking.CustomerEmail));
                message.Subject = $"Booking Confirmation - {booking.ServiceTypeDisplay}";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = GenerateBookingConfirmationHtml(booking);
                bodyBuilder.TextBody = GenerateBookingConfirmationText(booking);
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(smtpServer, smtpPort, enableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);
                await client.AuthenticateAsync(senderEmail, senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                // Log the error (you might want to implement proper logging)
                System.Diagnostics.Debug.WriteLine($"Email sending failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to send confirmation email: {ex.Message}", ex);
            }
        }

        private string GenerateBookingConfirmationHtml(ServiceBooking booking)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Booking Confirmation</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #1E293B; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}
        .content {{ background: #f8f9fa; padding: 30px; border-radius: 0 0 8px 8px; }}
        .booking-details {{ background: white; padding: 20px; border-radius: 8px; margin: 20px 0; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .detail-row {{ display: flex; justify-content: space-between; margin: 10px 0; padding: 8px 0; border-bottom: 1px solid #eee; }}
        .detail-label {{ font-weight: bold; color: #64748B; }}
        .detail-value {{ color: #1E293B; }}
        .status-confirmed {{ background: #10B981; color: white; padding: 8px 16px; border-radius: 20px; display: inline-block; font-weight: bold; }}
        .total-amount {{ font-size: 1.2em; font-weight: bold; color: #10B981; text-align: center; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 30px; color: #64748B; font-size: 0.9em; }}
        .contact-info {{ background: #e3f2fd; padding: 15px; border-radius: 8px; margin: 20px 0; }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>🎉 Booking Confirmation</h1>
        <p>Thank you for choosing Groovevie Software!</p>
    </div>
    
    <div class='content'>
        <p>Dear {booking.CustomerName},</p>
        
        <p>We're excited to confirm your booking! Here are the details:</p>
        
        <div class='booking-details'>
            <h3>📅 Booking Information</h3>
            <div class='detail-row'>
                <span class='detail-label'>Booking ID:</span>
                <span class='detail-value'>{booking.Id}</span>
            </div>
            <div class='detail-row'>
                <span class='detail-label'>Service Type:</span>
                <span class='detail-value'>{booking.ServiceTypeDisplay}</span>
            </div>
            <div class='detail-row'>
                <span class='detail-label'>Event Date:</span>
                <span class='detail-value'>{booking.EventDate:dddd, MMMM dd, yyyy}</span>
            </div>
            <div class='detail-row'>
                <span class='detail-label'>Number of Participants:</span>
                <span class='detail-value'>{booking.ParticipantsDisplay}</span>
            </div>
            <div class='detail-row'>
                <span class='detail-label'>Status:</span>
                <span class='detail-value'><span class='status-confirmed'>{booking.Status.ToUpper()}</span></span>
            </div>
        </div>
        
        <div class='booking-details'>
            <h3>👤 Customer Information</h3>
            <div class='detail-row'>
                <span class='detail-label'>Name:</span>
                <span class='detail-value'>{booking.CustomerName}</span>
            </div>
            <div class='detail-row'>
                <span class='detail-label'>Phone:</span>
                <span class='detail-value'>{booking.CustomerPhone}</span>
            </div>
            <div class='detail-row'>
                <span class='detail-label'>Email:</span>
                <span class='detail-value'>{booking.CustomerEmail}</span>
            </div>
        </div>
        
        <div class='total-amount'>
            💰 Total Amount: {booking.TotalAmountNaira}
        </div>
        
        <div class='contact-info'>
            <h4>📞 Need Help?</h4>
            <p>If you have any questions or need to make changes to your booking, please contact us:</p>
            <p><strong>Phone:</strong> +234 (0) 123 456 7890</p>
            <p><strong>Email:</strong> support@grooveviesoftware.com</p>
        </div>
        
        <p>We look forward to serving you!</p>
        
        <p>Best regards,<br>
        <strong>The Groovevie Software Team</strong></p>
    </div>
    
    <div class='footer'>
        <p>© 2025 TechTasker Solutions. All rights reserved.</p>
        <p>This is an automated message. Please do not reply to this email.</p>
    </div>
</body>
</html>";
        }

        private string GenerateBookingConfirmationText(ServiceBooking booking)
        {
            return $@"
BOOKING CONFIRMATION
====================

Dear {booking.CustomerName},

Thank you for choosing Groovevie Software! We're excited to confirm your booking.

BOOKING DETAILS:
- Booking ID: {booking.Id}
- Service Type: {booking.ServiceTypeDisplay}
- Event Date: {booking.EventDate:dddd, MMMM dd, yyyy}
- Number of Participants: {booking.ParticipantsDisplay}
- Status: {booking.Status.ToUpper()}

CUSTOMER INFORMATION:
- Name: {booking.CustomerName}
- Phone: {booking.CustomerPhone}
- Email: {booking.CustomerEmail}

TOTAL AMOUNT: {booking.TotalAmountNaira}

NEED HELP?
If you have any questions or need to make changes to your booking, please contact us:
- Phone: +234 (0) 123 456 7890
- Email: support@grooveviesoftware.com

We look forward to serving you!

Best regards,
The Groovevie Software Team

---
© 2025 TechTasker Solutions. All rights reserved.
This is an automated message. Please do not reply to this email.
";
        }

        public async Task<bool> SendBookingStatusUpdateAsync(ServiceBooking booking, string previousStatus)
        {
            try
            {
                if (string.IsNullOrEmpty(booking.CustomerEmail))
                {
                    return false; // Skip if no email provided
                }

                var emailConfig = _configuration.GetSection("Email");
                var smtpServer = emailConfig["SmtpServer"];
                var smtpPort = int.Parse(emailConfig["SmtpPort"] ?? "587");
                var senderEmail = emailConfig["SenderEmail"];
                var senderName = emailConfig["SenderName"];
                var senderPassword = emailConfig["SenderPassword"];
                var enableSsl = bool.Parse(emailConfig["EnableSsl"] ?? "true");

                if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(senderPassword))
                {
                    return false; // Skip if email not configured
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(senderName, senderEmail));
                message.To.Add(new MailboxAddress(booking.CustomerName, booking.CustomerEmail));
                message.Subject = $"Booking Status Update - {booking.ServiceTypeDisplay}";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = GenerateStatusUpdateHtml(booking, previousStatus);
                bodyBuilder.TextBody = GenerateStatusUpdateText(booking, previousStatus);
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(smtpServer, smtpPort, enableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);
                await client.AuthenticateAsync(senderEmail, senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Status update email failed: {ex.Message}");
                return false; // Don't throw for status updates
            }
        }

        private string GenerateStatusUpdateHtml(ServiceBooking booking, string previousStatus)
        {
            var statusIcon = booking.Status.ToLower() switch
            {
                "confirmed" => "✅",
                "inprogress" => "🔄",
                "completed" => "🎉",
                "cancelled" => "❌",
                _ => "📋"
            };

            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Booking Status Update</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #1E293B; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}
        .content {{ background: #f8f9fa; padding: 30px; border-radius: 0 0 8px 8px; }}
        .status-update {{ background: white; padding: 20px; border-radius: 8px; margin: 20px 0; box-shadow: 0 2px 4px rgba(0,0,0,0.1); text-align: center; }}
        .status-badge {{ padding: 10px 20px; border-radius: 25px; font-weight: bold; display: inline-block; margin: 10px; }}
        .status-confirmed {{ background: #10B981; color: white; }}
        .status-inprogress {{ background: #F59E0B; color: white; }}
        .status-completed {{ background: #059669; color: white; }}
        .status-cancelled {{ background: #DC2626; color: white; }}
        .status-pending {{ background: #6B7280; color: white; }}
        .booking-summary {{ background: #e3f2fd; padding: 15px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 30px; color: #64748B; font-size: 0.9em; }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>{statusIcon} Booking Status Update</h1>
        <p>Your booking status has been updated</p>
    </div>
    
    <div class='content'>
        <p>Dear {booking.CustomerName},</p>
        
        <div class='status-update'>
            <h3>Status Changed</h3>
            <p>From: <span class='status-badge status-{previousStatus.ToLower()}'>{previousStatus.ToUpper()}</span></p>
            <p>To: <span class='status-badge status-{booking.Status.ToLower()}'>{booking.Status.ToUpper()}</span></p>
        </div>
        
        <div class='booking-summary'>
            <h4>📋 Booking Summary</h4>
            <p><strong>Booking ID:</strong> {booking.Id}</p>
            <p><strong>Service:</strong> {booking.ServiceTypeDisplay}</p>
            <p><strong>Event Date:</strong> {booking.EventDate:dddd, MMMM dd, yyyy}</p>
            <p><strong>Participants:</strong> {booking.ParticipantsDisplay}</p>
            <p><strong>Total Amount:</strong> {booking.TotalAmountNaira}</p>
        </div>
        
        <p>If you have any questions, please don't hesitate to contact us.</p>
        
        <p>Best regards,<br>
        <strong>The Groovevie Software Team</strong></p>
    </div>
    
    <div class='footer'>
        <p>© 2025 TechTasker Solutions. All rights reserved.</p>
    </div>
</body>
</html>";
        }

        private string GenerateStatusUpdateText(ServiceBooking booking, string previousStatus)
        {
            return $@"
BOOKING STATUS UPDATE
====================

Dear {booking.CustomerName},

Your booking status has been updated:

FROM: {previousStatus.ToUpper()}
TO: {booking.Status.ToUpper()}

BOOKING SUMMARY:
- Booking ID: {booking.Id}
- Service: {booking.ServiceTypeDisplay}
- Event Date: {booking.EventDate:dddd, MMMM dd, yyyy}
- Participants: {booking.ParticipantsDisplay}
- Total Amount: {booking.TotalAmountNaira}

If you have any questions, please don't hesitate to contact us.

Best regards,
The Groovevie Software Team

---
© 2025 TechTasker Solutions. All rights reserved.
";
        }
    }
}