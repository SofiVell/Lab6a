using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public interface IMembership
    {
        bool HasAccessTo(string serviceName);
    }
}
