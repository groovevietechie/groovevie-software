using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;
using System.ComponentModel;
using GroovevieSoftware.Helpers;

namespace GroovevieSoftware.Models
{
    [Table("order_details_with_options")]
    public class OrderDetails : BaseModel, INotifyPropertyChanged
    {
        [PrimaryKey("order_id")]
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
        public string? PaymentMethod { get; set; }
        
        [Column("payment_status")]
        public string PaymentStatus { get; set; } = "pending";
        
        [Column("total_amount")]
        public decimal TotalAmount { get; set; }
        
        [Column("order_created_at")]
        public DateTime CreatedAt { get; set; }
        
        [Column("order_updated_at")]
        public DateTime UpdatedAt { get; set; }
        
        [Column("items")]
        public object? Items { get; set; } // JSON array of order items with menu item names and options

        // Computed properties for display
        public string TotalAmountNaira => CurrencyHelper.FormatNaira(TotalAmount);
        public string PaymentMethodDisplay => PaymentMethod switch
        {
            "cash" => "Cash",
            "card" => "Card",
            "transfer" => "Bank Transfer",
            "pos" => "POS",
            _ => PaymentMethod ?? "Not specified"
        };
        
        public string ItemsDisplay => GetItemsDisplay();
        public int ItemCount => GetItemCount();
        public List<OrderItemDetail> OrderItemDetails => GetOrderItemDetails();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string GetItemsDisplay()
        {
            try
            {
                if (Items == null) 
                {
                    System.Diagnostics.Debug.WriteLine("Items is null");
                    return "No items";
                }
                
                var itemsJson = Items.ToString();
                System.Diagnostics.Debug.WriteLine($"Items JSON: {itemsJson}");
                
                if (string.IsNullOrEmpty(itemsJson) || itemsJson == "null") 
                {
                    System.Diagnostics.Debug.WriteLine("Items JSON is null or empty");
                    return "No items";
                }

                // Try multiple deserialization approaches
                List<OrderItemDetail>? itemDetails = null;

                // Approach 1: Standard JSON with snake_case
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
                    };
                    itemDetails = JsonSerializer.Deserialize<List<OrderItemDetail>>(itemsJson, options);
                }
                catch (Exception ex1)
                {
                    System.Diagnostics.Debug.WriteLine($"Snake case parsing failed: {ex1.Message}");
                }

                // Approach 2: Try without snake case policy
                if (itemDetails == null)
                {
                    try
                    {
                        var options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };
                        itemDetails = JsonSerializer.Deserialize<List<OrderItemDetail>>(itemsJson, options);
                    }
                    catch (Exception ex2)
                    {
                        System.Diagnostics.Debug.WriteLine($"Standard parsing failed: {ex2.Message}");
                    }
                }

                // Approach 3: Simple text parsing as fallback
                if (itemDetails == null || itemDetails.Count == 0)
                {
                    System.Diagnostics.Debug.WriteLine("JSON parsing failed, trying text parsing");
                    return ParseItemsFromText(itemsJson);
                }

                System.Diagnostics.Debug.WriteLine($"Parsed {itemDetails.Count} items");
                
                // Show first few items, with count if more
                var displayItems = itemDetails.Take(2).Select(item => 
                {
                    var baseDisplay = $"{item.Quantity}x {item.MenuItemName}";
                    if (item.SelectedOptions != null && item.SelectedOptions.Count > 0)
                    {
                        var optionsCount = item.SelectedOptions.Count;
                        baseDisplay += $" (+{optionsCount} option{(optionsCount > 1 ? "s" : "")})";
                    }
                    return baseDisplay;
                }).ToList();
                
                if (itemDetails.Count > 2)
                {
                    displayItems.Add($"+ {itemDetails.Count - 2} more");
                }
                
                var result = string.Join(", ", displayItems);
                System.Diagnostics.Debug.WriteLine($"Items display result: {result}");
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing items: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Items raw data: {Items}");
                return "Order items";
            }
        }

        private string ParseItemsFromText(string itemsJson)
        {
            try
            {
                // Simple text-based parsing for menu_item_name
                if (itemsJson.Contains("menu_item_name"))
                {
                    var items = new List<string>();
                    var lines = itemsJson.Split(',');
                    
                    string? currentName = null;
                    string? currentQuantity = null;
                    
                    foreach (var line in lines)
                    {
                        if (line.Contains("\"menu_item_name\""))
                        {
                            var nameStart = line.IndexOf(":") + 1;
                            currentName = line.Substring(nameStart).Trim().Trim('"', ' ');
                        }
                        else if (line.Contains("\"quantity\""))
                        {
                            var qtyStart = line.IndexOf(":") + 1;
                            currentQuantity = line.Substring(qtyStart).Trim().Trim('"', ' ', ',', '}');
                        }
                        
                        if (!string.IsNullOrEmpty(currentName) && !string.IsNullOrEmpty(currentQuantity))
                        {
                            items.Add($"{currentQuantity}x {currentName}");
                            currentName = null;
                            currentQuantity = null;
                        }
                    }
                    
                    if (items.Count > 0)
                    {
                        return items.Count > 2 ? 
                            $"{string.Join(", ", items.Take(2))} + {items.Count - 2} more" : 
                            string.Join(", ", items);
                    }
                }
                
                return "Food Items";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Text parsing failed: {ex.Message}");
                return "Order Items";
            }
        }

        private int GetItemCount()
        {
            try
            {
                if (Items == null) return 0;
                
                var itemsJson = Items.ToString();
                if (string.IsNullOrEmpty(itemsJson) || itemsJson == "null") return 0;

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
                };

                var itemDetails = JsonSerializer.Deserialize<List<OrderItemDetail>>(itemsJson, options);
                return itemDetails?.Sum(x => x.Quantity) ?? 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error counting items: {ex.Message}");
                return 0;
            }
        }

        private List<OrderItemDetail> GetOrderItemDetails()
        {
            try
            {
                if (Items == null) return new List<OrderItemDetail>();
                
                var itemsJson = Items.ToString();
                if (string.IsNullOrEmpty(itemsJson) || itemsJson == "null") return new List<OrderItemDetail>();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
                };

                return JsonSerializer.Deserialize<List<OrderItemDetail>>(itemsJson, options) ?? new List<OrderItemDetail>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing order item details: {ex.Message}");
                return new List<OrderItemDetail>();
            }
        }
    }

    public class OrderItemDetail
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        
        [JsonPropertyName("menu_item_id")]
        public Guid MenuItemId { get; set; }
        
        [JsonPropertyName("menu_item_name")]
        public string MenuItemName { get; set; } = string.Empty;
        
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
        
        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }
        
        [JsonPropertyName("item_note")]
        public string? ItemNote { get; set; }
        
        [JsonPropertyName("selected_options")]
        public List<OrderItemOption>? SelectedOptions { get; set; }
        
        [JsonPropertyName("total_with_options")]
        public decimal? TotalWithOptions { get; set; }
        
        // Computed properties
        public decimal TotalPrice => TotalWithOptions ?? (Quantity * UnitPrice);
        public string TotalPriceNaira => CurrencyHelper.FormatNaira(TotalPrice);
        public string UnitPriceNaira => CurrencyHelper.FormatNaira(UnitPrice);
        public string QuantityDisplay => $"{Quantity}x";
        public string ItemDisplay => $"{QuantityDisplay} {MenuItemName}";
        
        // Options display
        public bool HasOptions => SelectedOptions != null && SelectedOptions.Count > 0;
        public string OptionsDisplay => HasOptions 
            ? string.Join(", ", SelectedOptions!.Select(o => o.OptionDisplay))
            : string.Empty;
    }
}