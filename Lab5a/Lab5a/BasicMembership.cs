using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    class BasicMembership : IMembership
    {
        public bool HasAccessTo(string serviceName)
        {
            serviceName = serviceName.ToLower();
            return serviceName == "yoga" || serviceName == "gym";
        }

        public override string ToString() => "Basic Membership";
    }

}
