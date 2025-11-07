using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public abstract class Service
    {
        public string Name { get; protected set; }

        public Service(string name)
        {
            Name = name;
        }

        public override string ToString() => Name;
    }
}
