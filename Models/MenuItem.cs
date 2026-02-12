using System;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Models
{
    [Table("menu_items")]
    public class MenuItem : BaseModel
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }
        
        [Column("business_id")]
        public Guid BusinessId { get; set; }
        
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        
        [Column("description")]
        public string? Description { get; set; }
        
        [Column("price")]
        public decimal Price { get; set; }
        
        [Column("category")]
        public string? Category { get; set; }
        
        [Column("image_url")]
        public string? ImageUrl { get; set; }
        
        [Column("is_available")]
        public bool IsAvailable { get; set; } = true;
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Computed properties
        public string PriceNaira => CurrencyHelper.FormatNaira(Price);
        public string AvailabilityStatus => IsAvailable ? "Available" : "Unavailable";
    }
}