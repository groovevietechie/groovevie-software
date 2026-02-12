using System;
using System.Text.Json.Serialization;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Models
{
    public class OrderItemOption
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        
        [JsonPropertyName("option_id")]
        public Guid OptionId { get; set; }
        
        [JsonPropertyName("option_name")]
        public string OptionName { get; set; } = string.Empty;
        
        [JsonPropertyName("option_price")]
        public decimal OptionPrice { get; set; }

        // Computed properties for display
        public string OptionPriceNaira => CurrencyHelper.FormatNaira(OptionPrice);
        public string OptionDisplay => OptionPrice > 0 
            ? $"{OptionName} (+{OptionPriceNaira})" 
            : OptionName;
    }
}