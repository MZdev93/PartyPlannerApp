using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartyPlannerApp
{
    public class Guest
    {
        public string Name { get; set; }    
        public string Surname { get; set; }
        public int Age { get; set; }
        public bool Vip { get; set; }
        public bool Invited { get; set; }
        public bool Confirmed { get; set; }
        public bool Declined { get; set; }
    }
}
