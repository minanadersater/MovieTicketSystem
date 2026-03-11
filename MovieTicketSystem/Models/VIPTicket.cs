using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem.Models
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50;

        public VIPTicket(string movie, decimal price, bool lounge)
            : base(movie, price)
        {
            LoungeAccess = lounge;
        }

        public override string ToString()
        {
            string lounge = LoungeAccess ? "Yes" : "No";

            return base.ToString() +
                   $" | Lounge: {lounge} | Service Fee: {ServiceFee} EGP";
        }
    }
}
