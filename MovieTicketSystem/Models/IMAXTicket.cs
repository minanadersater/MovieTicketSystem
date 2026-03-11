using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem.Models
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movie, decimal price, bool is3D)
            : base(movie, price)
        {
            Is3D = is3D;

            if (Is3D)
                Price += 30;
        }

        public override string ToString()
        {
            string type = Is3D ? "Yes" : "No";

            return base.ToString() + $" | IMAX 3D: {type}";
        }
    }
}
