using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public class YogaClass : Service, IGroupActivity, IRequiresPreBooking
    {
        public YogaClass() : base("Yoga") { }

        public string GetSchedule() => "Пн, Ср, Пт — 10:00 або 18:00";
        public bool RequiresBooking() => true;
    }
}
