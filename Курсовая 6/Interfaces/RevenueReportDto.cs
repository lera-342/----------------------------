using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public class ProductSalesLineDto
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Sum { get; set; }
    }
    
     public class DailySalesDto
     {
        public DateTime Day { get; set; }
        public double Sum { get; set; }
     }
    
    public class RevenueReportDto
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public int OrdersCount { get; set; }
        public double Revenue { get; set; }
        
        public List<ProductSalesLineDto> Products { get; set; } = new();
    }
}
