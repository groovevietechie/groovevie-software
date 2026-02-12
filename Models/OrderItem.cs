using System;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Models
{
    [Table("order_items")]
    public class OrderItem : BaseModel
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }
        
        [Column("order_id")]
        public Guid OrderId { get; set; }
        
        [Column("menu_item_id")]
        public Guid MenuItemId { get; set; }
        
        [Column("quantity")]
        public int Quantity { get; set; }
        
        [Column("unit_price")]
        public decimal UnitPrice { get; set; }
        
        [Column("item_note")]
        public string? ItemNote { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        // Computed properties
        public decimal TotalPrice => Quantity * UnitPrice;
        public string TotalPriceNaira => CurrencyHelper.FormatNaira(TotalPrice);
        public string UnitPriceNaira => CurrencyHelper.FormatNaira(UnitPrice);
        
        // Navigation property (will be populated when we join with menu_items)
        public MenuItem? MenuItem { get; set; }
        
        // Display properties
        public string ItemName => MenuItem?.Name ?? "Unknown Item";
        public string QuantityDisplay => $"{Quantity}x";
        public string ItemDisplay => $"{QuantityDisplay} {ItemName}";
    }
}