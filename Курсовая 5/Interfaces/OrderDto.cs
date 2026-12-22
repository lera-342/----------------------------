using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public double Total { get; set; }
        public string Status { get; set; }
        public string DeliveryType { get; set; }
        public string AddressInfo { get; set; } 
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
