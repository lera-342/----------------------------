using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain
{
    [BsonIgnoreExtraElements]   
    public class client
    {
        public client()
        {
            subscription = new HashSet<subscription>();
        }

        [BsonElement("client_id")]
        public int client_id { get; set; }

        [BsonElement("full_name")]
        public string full_name { get; set; }

        [BsonElement("birth_date")]
        public DateTime birth_date { get; set; }

        [BsonElement("contacts")]
        public string contacts { get; set; }

        [BsonElement("gender")]
        public string gender { get; set; }

        [BsonIgnore]   
        public virtual ICollection<subscription> subscription { get; set; }
    }
}