using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public class AccessDeniedException : Exception
    {
        public AccessDeniedException(string clientName, string membership, string workoutName)
            : base($"У клієнта {clientName} ({membership}) немає доступу до тренування \"{workoutName}\".") { }
    }
}
