using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Plant: Product
    { 
        public string Botanical_name { get; set; } 
        public double Recom_diametr { get; set; } 
        public LightRequirement Light_requirement { get; set; }
        
        public int Water_day { get; set; } 
        

    }
}
