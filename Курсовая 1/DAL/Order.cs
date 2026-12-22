using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public class Order
    { 
        public int Id { get; set; } 
        public double Total_amount { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Items { get; set; }=new List<OrderItem>();
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } 

    }
}
