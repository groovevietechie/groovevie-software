using System;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;

namespace GroovevieSoftware.Models
{
    [Table("businesses")]
    public class Business : BaseModel
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }
        
        [Column("owner_id")]
        public Guid OwnerId { get; set; }
        
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        
        [Column("slug")]
        public string Slug { get; set; } = string.Empty;
        
        [Column("address")]
        public string Address { get; set; } = string.Empty;
        
        [Column("phone")]
        public string Phone { get; set; } = string.Empty;
        
        [Column("hours")]
        public object? Hours { get; set; } // JSONB
        
        [Column("logo_url")]
        public string LogoUrl { get; set; } = string.Empty;
        
        [Column("theme_color_hex")]
        public string ThemeColorHex { get; set; } = string.Empty;
        
        [Column("payment_account_number")]
        public string PaymentAccountNumber { get; set; } = string.Empty;
        
        [Column("payment_account_name")]
        public string PaymentAccountName { get; set; } = string.Empty;
        
        [Column("payment_bank")]
        public string PaymentBank { get; set; } = string.Empty;
        
        [Column("is_active")]
        public bool IsActive { get; set; }
    }
}