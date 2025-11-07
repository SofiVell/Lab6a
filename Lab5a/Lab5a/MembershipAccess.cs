using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public class MembershipAccess : IAccessCheckStrategy
    {
        public bool HasAccess(Client client, Service service)
        {
            if (service is Massage && client.Membership is BasicMembership)
            {
                return false;
            }
            return client.Membership.HasAccessTo(service.Name);
        }
    }
}
