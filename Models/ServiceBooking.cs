using System;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;
using System.ComponentModel;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Models
{
    [Table("service_bookings")]
    public class ServiceBooking : BaseModel, INotifyPropertyChanged
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }
        
        [Column("business_id")]
        public Guid BusinessId { get; set; }
        
        [Column("customer_name")]
        public string CustomerName { get; set; } = string.Empty;
        
        [Column("customer_phone")]
        public string CustomerPhone { get; set; } = string.Empty;
        
        [Column("customer_email")]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Column("service_type")]
        public string ServiceType { get; set; } = "roomBooking"; // roomBooking, partyBooking
        
        private string _status = "pending";
        [Column("status")]
        public string Status 
        { 
            get => _status;
            set 
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }
        
        [Column("booking_date")]
        public DateTime BookingDate { get; set; }
        
        [Column("event_date")]
        public DateTime EventDate { get; set; }
        
        [Column("number_of_participants")]
        public int NumberOfParticipants { get; set; }
        
        [Column("total_amount")]
        public decimal TotalAmount { get; set; }
        
        [Column("service_details")]
        public object? ServiceDetails { get; set; } // JSONB
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Computed properties for display
        public string TotalAmountNaira => CurrencyHelper.FormatNaira(TotalAmount);
        public string ServiceDetailsDisplay => GetServiceDetailsDisplay();
        public string ServiceTypeDisplay => ServiceType == "roomBooking" ? "Room Booking" : "Party Booking";
        public string ParticipantsDisplay => $"{NumberOfParticipants} participant{(NumberOfParticipants != 1 ? "s" : "")}";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string GetServiceDetailsDisplay()
        {
            if (ServiceDetails != null)
            {
                try
                {
                    // Parse service details JSON for display
                    return $"{ServiceTypeDisplay} for {ParticipantsDisplay}";
                }
                catch
                {
                    return ServiceTypeDisplay;
                }
            }
            return ServiceTypeDisplay;
        }
    }
}