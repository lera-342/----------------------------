using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Domain
{
    public class Order
    { 
        public int Id { get; set; } 
        public double Total_amount { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Items { get; set; }=new List<OrderItem>();
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string DeliveryType { get; set; } = "Pickup"; // Pickup | Delivery
        public string? PickupPoint { get; set; }
        public double? DeliveryLat { get; set; }
        public double? DeliveryLon { get; set; }
        public string? DeliveryAddress { get; set; }

    }
}
