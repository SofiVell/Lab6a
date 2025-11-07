using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public interface IAccessCheckStrategy
    {
        bool HasAccess(Client client, Service service);
    }
}