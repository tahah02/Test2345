using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ChannelApp.Models;

namespace ChannelApp.DTOs
{
    public class OrderItemRequest
    {
        [Required(ErrorMessage = "MenuItemId is required")]
        public int MenuItemId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be strictly greater than 0")]
        public int Quantity { get; set; }
    }

    public class CreateOrderRequest
    {
        [Required(ErrorMessage = "QrCodeToken is required")]
        public string QrCodeToken { get; set; } = string.Empty;

        [Required(ErrorMessage = "CustomerName is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "CustomerName must be between 2 and 100 characters")]
        public string CustomerName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "SpecialInstructions cannot exceed 500 characters")]
        public string? SpecialInstructions { get; set; }

        [Required(ErrorMessage = "Items are required")]
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderItemResponse
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set;
        }
        public decimal Subtotal { get; set;
        }
    }

    public class OrderResponse
    {
        public int Id { get; set; }
        public string OrderReference { get; set; } = string.Empty;
        public int TableId { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set;
        }
        public string? SpecialInstructions { get; set; }
        public List<OrderItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        [Required(ErrorMessage = "Status is required")]
        public OrderStatus Status { get; set; }
    }
}
