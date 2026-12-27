using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
namespace Domain
{
    public class CartItem
    { 
        public int Id { get; set; }
        public int Quantity { get; set; }
        public double Purchase_price { get; set; }
        public int CustomerId { get; set; }      
        public Customer Customer { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
        [NotMapped]
        public double LineTotal => Quantity * Purchase_price;
    }
}
