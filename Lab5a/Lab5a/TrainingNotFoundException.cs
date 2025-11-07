using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    public class TrainingNotFoundException : Exception
    {
        public TrainingNotFoundException()
            : base("Такого номера або тренування немає, спробуйте ще раз.") { }
    }
}
