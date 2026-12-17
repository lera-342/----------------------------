using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public class subscriptiondto
    {
        public int id { get; set; }
        public string ClientName { get; set; }
        public int client_id { get; set; }
        public DateTime purchase_date { get; set; }
        public DateTime validity_period { get; set; }
        public decimal? discount { get; set; }
        public decimal? cost { get; set; }
        public int? total_class { get; set; }
        public int? remaining_class { get; set; }
        public decimal? final_cost { get; set; }
        public decimal? social_discount { get; set; }
    }
}
