using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Pot : Product 
    {
        public double Diametr_inner {  get; set; }
        public double Height { get; set; }
        public PotMaterial Material { get; set; }
        public string Color { get; set; } 
        

    }
}
