using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Customer : User
    { 
        public string CustomerStat { get; set; } 
        public List <Order> Orders { get; set; }= new List<Order>();
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

    }
}
