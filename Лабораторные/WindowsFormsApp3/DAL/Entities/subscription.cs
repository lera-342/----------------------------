using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DAL;

namespace DAL 
{
    [Table("subscription")]
    public class subscription
    {
        [Key]
        public int subscription_id { get; set; }
        public int client_id { get; set; }
        public DateTime purchase_date { get; set; }
        public DateTime validity_period { get; set; }
        public decimal? discount { get; set; }
        public decimal? cost { get; set; }
        public int? total_class { get; set; }
        public int? remaining_class { get; set; }
        public decimal? final_cost { get; set; }
        public decimal? social_discount { get; set; }

        public virtual client client { get; set; }
    }
}