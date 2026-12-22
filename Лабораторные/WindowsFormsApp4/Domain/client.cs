using System;
using System.Collections.Generic;

namespace Domain
{
    
    public class client
    {
        public client()
        {
            subscription = new HashSet<subscription>();
        }

        
        public int client_id { get; set; }

        
        public string full_name { get; set; }

        
        public DateTime birth_date { get; set; }

       
        public string contacts { get; set; }

        
        public string gender { get; set; }

        public virtual ICollection<subscription> subscription { get; set; }
    }
}