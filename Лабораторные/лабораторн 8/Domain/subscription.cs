using System;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain
{
    [BsonIgnoreExtraElements]
    public class subscription
    {
        [BsonElement("subscription_id")]
        public int subscription_id { get; set; }

        [BsonElement("client_id")]
        public int client_id { get; set; }

        [BsonElement("purchase_date")]
        public DateTime purchase_date { get; set; }

        [BsonElement("validity_period")]
        public DateTime validity_period { get; set; }

        [BsonElement("discount")]
        public decimal? discount { get; set; }

        [BsonElement("cost")]
        public decimal? cost { get; set; }

        [BsonElement("total_class")]
        public int? total_class { get; set; }

        [BsonElement("remaining_class")]
        public int? remaining_class { get; set; }

        [BsonElement("final_cost")]
        public decimal? final_cost { get; set; }

        [BsonElement("social_discount")]
        public decimal? social_discount { get; set; }

        [BsonIgnore]
        public virtual client client { get; set; }
    }
}