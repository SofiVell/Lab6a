using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public class Client
    {
        public string Name { get; private set; }
        public IMembership Membership { get; private set; }

        public Client(string name, IMembership membership)
        {
            Name = name;
            Membership = membership;
        }

        public override string ToString() => $"{Name} ({Membership})";
    }
}
