using System;

namespace ChannelApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be strictly greater than zero.");
                }
                _quantity = value;
            }
        }
        private int _quantity;

        public decimal UnitPrice { get; set;
        }
        public decimal Subtotal => UnitPrice * Quantity;
    }
}
