using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public class ClientNotFoundException : Exception
    {
        public ClientNotFoundException(string name)
            : base($"Клієнта з ім’ям \"{name}\" не знайдено у базі.") { }
    }
}
