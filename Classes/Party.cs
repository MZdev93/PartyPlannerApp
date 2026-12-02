using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartyPlannerApp
{
    public class Party
    {
        public string Name { get; set; }
        public Location Location { get; set; }
        public DateTime StartingTime { get; set; }
        public DateTime EndingTime { get; set; }
        public bool StrictStartingTime { get; set; }
        public bool StrictEndingTime { get; set; }
        public List<Todo> Todos { get; set; }
        public List<Guest> InvitedGuests { get; set; }
        public List<Guest> ConfirmedGuests { get; set; }
        public List<Guest> DeclinedGuests { get; set; }
        public int Budget { get; set; }
        public List<Consumable> Consumables { get; set; }
    }
}
