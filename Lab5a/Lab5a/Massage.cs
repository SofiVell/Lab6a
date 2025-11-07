using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public class Massage : Service, IRequiresPreBooking
    {
        public Massage() : base("Massage") { }

        public bool RequiresBooking() => true;
    }
}
