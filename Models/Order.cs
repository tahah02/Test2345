using System;
using System.Collections.Generic;

namespace ChannelApp.Models
{
    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Preparing,
        Ready,
        Completed,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }
        public string OrderReference { get; set; } = string.Empty;
        public int TableId { get; set; }
        public Table Table { get; set; } = null!;
        public string CustomerName { get; set; } = string.Empty;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal TotalAmount { get; set; }
        public string? SpecialInstructions { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        public void UpdateStatus(OrderStatus newStatus)
        {
            if (Status == OrderStatus.Completed || Status == OrderStatus.Cancelled)
            {
                throw new InvalidOperationException($"Cannot transition from terminal state {Status}");
            }

            if (newStatus == OrderStatus.Cancelled)
            {
                if (Status == OrderStatus.Preparing || Status == OrderStatus.Ready)
                {
                    throw new InvalidOperationException("Cannot cancel order once preparation has started.");
                }
                Status = newStatus;
                UpdatedAt = DateTime.UtcNow;
                return;
            }

            // Unidirectional state machine validation
            bool isValidTransition = (Status, newStatus) switch
            {
                (OrderStatus.Pending, OrderStatus.Confirmed) => true,
                (OrderStatus.Confirmed, OrderStatus.Preparing) => true,
                (OrderStatus.Preparing, OrderStatus.Ready) => true,
                (OrderStatus.Ready, OrderStatus.Completed) => true,
                _ => false
            };

            if (!isValidTransition)
            {
                throw new InvalidOperationException($"Invalid state transition from {Status} to {newStatus}");
            }

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
