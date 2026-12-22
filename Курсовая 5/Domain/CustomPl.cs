using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class CustomPl
    { 
        public int Id { get; set; }
        public double Total_pr {  get; set; }
        public int PlantId { get; set; }
        public Plant Plant { get; set; }

        public int PotId { get; set; }
        public Pot Pot { get; set; }
    }
}
