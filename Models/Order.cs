using System;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;
using System.ComponentModel;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Models
{
    [Table("orders")]
    public class Order : BaseModel, INotifyPropertyChanged
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }
        
        [Column("business_id")]
        public Guid BusinessId { get; set; }
        
        [Column("customer_id")]
        public Guid? CustomerId { get; set; }
        
        [Column("seat_label")]
        public string SeatLabel { get; set; } = string.Empty;
        
        [Column("customer_note")]
        public string? CustomerNote { get; set; }
        
        private string _status = "new";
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
        
        [Column("payment_method")]
        public string? PaymentMethod { get; set; } // cash, card, transfer, pos
        
        [Column("payment_status")]
        public string PaymentStatus { get; set; } = "pending"; // pending, paid, failed, cancelled, confirmed
        
        [Column("total_amount")]
        public decimal TotalAmount { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
        
        [Column("estimated_ready_time")]
        public DateTime? EstimatedReadyTime { get; set; }
        
        [Column("estimated_delivery_time")]
        public DateTime? EstimatedDeliveryTime { get; set; }
        
        [Column("business_comment")]
        public string? BusinessComment { get; set; }
        
        [Column("transfer_code")]
        public string? TransferCode { get; set; }
        
        [Column("customer_phone")]
        public string? CustomerPhone { get; set; }
        
        [Column("order_type")]
        public string OrderType { get; set; } = "table"; // table, room, home
        
        [Column("payment_confirmed_at")]
        public DateTime? PaymentConfirmedAt { get; set; }
        
        [Column("delivery_address")]
        public string? DeliveryAddress { get; set; }

        // Navigation properties
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Computed properties for display
        public string TotalAmountNaira => CurrencyHelper.FormatNaira(TotalAmount);
        public string OrderTypeDisplay => OrderType switch
        {
            "table" => "Table Service",
            "room" => "Room Service", 
            "home" => "Home Delivery",
            _ => OrderType
        };
        public string PaymentMethodDisplay => PaymentMethod switch
        {
            "cash" => "Cash",
            "card" => "Card",
            "transfer" => "Bank Transfer",
            "pos" => "POS",
            _ => PaymentMethod ?? "Not specified"
        };
        
        public int ItemCount => OrderItems?.Sum(x => x.Quantity) ?? 0;
        public string ItemsDisplay => GetItemsDisplay();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string GetItemsDisplay()
        {
            if (OrderItems == null || OrderItems.Count == 0)
                return "No items";

            if (OrderItems.Count == 1)
                return OrderItems[0].ItemDisplay;

            var firstItem = OrderItems[0].ItemDisplay;
            return $"{firstItem} + {OrderItems.Count - 1} more";
        }
    }
}