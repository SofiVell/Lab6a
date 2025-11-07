using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    class PremiumMembership : IMembership
    {
        public bool HasAccessTo(string serviceName) => true;

        public override string ToString() => "Premium Membership";
    }
}
