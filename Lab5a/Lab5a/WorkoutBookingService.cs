using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5a
{
    class WorkoutBookingService
    {
        public void BookWorkout(Client client, Service service, IAccessCheckStrategy accessStrategy)
        {
            try
            {
                Console.WriteLine($"\nСпроба забронювати \"{service.Name}\" для {client.Name}...");

                if (!accessStrategy.HasAccess(client, service))
                    throw new AccessDeniedException(client.Name, client.Membership.ToString(), service.Name);

                Console.WriteLine($"Успішно заброньовано \"{service.Name}\" для {client.Name}!");
            }
            catch (AccessDeniedException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
