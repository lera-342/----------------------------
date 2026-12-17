using System;



namespace Domain
{
    
    public class subscription
    {
        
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