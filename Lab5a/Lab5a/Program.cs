//Варіант 8

using System;
using System.Globalization;
using System.Xml.Linq;

namespace Lab5a
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Dictionary<string, IMembership> clients = new Dictionary<string, IMembership>(StringComparer.OrdinalIgnoreCase)
            {
                { "Олена", new BasicMembership() },
                { "Богдан", new PremiumMembership() },
                { "Марина", new BasicMembership() },
                { "Дмитро", new PremiumMembership() },
                { "Катерина", new BasicMembership() }
            };

            Console.WriteLine("Ласкаво просимо до нашого фітнес-клубу!\n");
            Console.WriteLine("Години роботи клубу: з 08:00 до 21:00\n");

            try
            {
                Console.Write("Введіть ваше ім’я: ");
                string name = Console.ReadLine()?.Trim();

                Client client;

                if (string.IsNullOrWhiteSpace(name) || !clients.ContainsKey(name))
                    throw new ClientNotFoundException(name);

                client = new Client(name, clients[name]);

                Console.WriteLine($"\nВітаємо, {client.Name}! Ваш абонемент: {client.Membership}\n");
                HandleServiceSelection(client, new MembershipAccess());
            }
            catch (ClientNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                Console.Write("Бажаєте скористатись послугою за разову оплату? (так/ні) Оплатити можна на місці зручним для вас способом: ");
                string answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == "так")
                {
                    Console.Write("Введіть ім’я для бронювання: ");
                    string guestName = Console.ReadLine()?.Trim();
                    Client guest = new Client(string.IsNullOrWhiteSpace(guestName) ? "Гість" : guestName, new BasicMembership());
                    HandleServiceSelection(guest, new PayPerUseAccess());
                }
                else
                {
                    Console.WriteLine("Дякуємо за відвідування. До побачення!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Сталася невідома помилка: {ex.Message}");
            }

            Console.WriteLine("\n--- Програма завершила роботу ---");
        }

        static void HandleServiceSelection(Client client, IAccessCheckStrategy strategy)
        {
            List<Service> services = new List<Service>
            {
                new YogaClass(),
                new GymAccess(),
                new Massage()
            };

            WorkoutBookingService bookingService = new WorkoutBookingService();

            Console.WriteLine("\nНаші сервіси:");
            for (int i = 0; i < services.Count; i++)
                Console.WriteLine($"{i + 1}. {services[i]}");

            if (strategy is not PayPerUseAccess)
            {
                Console.WriteLine("\nДоступ до сервісів:");
                Console.WriteLine("- Basic Membership: Yoga, Gym");
                Console.WriteLine("- Premium Membership: Yoga, Gym, Massage\n");
            }

            try
            {
                Console.Write("\nОберіть сервіс (назву або номер): ");
                string choice = Console.ReadLine()?.Trim();

                Service selectedService;
                if (int.TryParse(choice, out int num))
                {
                    if (num < 1 || num > services.Count)
                        throw new TrainingNotFoundException();
                    selectedService = services[num - 1];
                }
                else
                {
                    selectedService = services.FirstOrDefault(s => s.Name.Equals(choice, StringComparison.OrdinalIgnoreCase))
                        ?? throw new TrainingNotFoundException();
                }

                bool hasAccess = strategy.HasAccess(client, selectedService);
                if (!hasAccess)
                    throw new AccessDeniedException(client.Name, client.Membership.ToString(), selectedService.Name);

                if (selectedService.Name.Equals("Yoga", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nYoga проводиться у групах у такі дні: понеділок, середа, п’ятниця.");
                    Console.WriteLine("Доступні години: 10:00 або 18:00.");

                    string[] allowedDays = { "пн", "ср", "пт", "понеділок", "середа", "п’ятниця" };
                    string[] allowedTimes = { "10", "18" };

                    string day;
                    while (true)
                    {
                        Console.Write("Введіть день (пн, ср, пт): ");
                        day = Console.ReadLine()?.Trim().ToLower();

                        if (allowedDays.Contains(day))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Yoga проводиться лише у понеділок, середу або п’ятницю. Спробуйте ще раз.\n");
                        }
                    }

                    string timeInput;
                    while (true)
                    {
                        Console.Write("Введіть годину (10 або 18): ");
                        timeInput = Console.ReadLine()?.Trim();

                        if (allowedTimes.Contains(timeInput))
                        {
                            Console.WriteLine($"Ви успішно записалися на Yoga у {day} о {timeInput}:00.\n");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Можна записатися лише на 10:00 або 18:00. Спробуйте ще раз.\n");
                        }
                    }

                    return;
                }

                if (selectedService is IRequiresPreBooking preBooking && preBooking.RequiresBooking())
                {
                    Console.WriteLine("\nЦя послуга потребує попереднього запису.");
                    Console.WriteLine("Години роботи масажного кабінету: з 10:00 до 19:00. Будь ласка, оберіть час в цьому проміжку.");

                    DateTime selectedTime;
                    while (true)
                    {
                        Console.Write("Введіть бажану годину (наприклад, 10:00): ");
                        string timeInput = Console.ReadLine()?.Trim();

                        if (DateTime.TryParseExact(timeInput, "H:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out selectedTime)
                            || DateTime.TryParseExact(timeInput, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out selectedTime))
                        {
                            if (selectedTime.Hour >= 10 && selectedTime.Hour <= 19)
                            {
                                Console.WriteLine($"Запис підтверджено на {selectedTime:HH:mm}.\n");
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Година поза межами роботи масажного кабінету: з 10:00 до 19:00. Будь ласка, оберіть час в цьому проміжку.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Невірний формат часу. Спробуйте ще раз (наприклад, 09:30).");
                        }
                    }
                }

                if (selectedService is IGroupActivity group)
                    Console.WriteLine($"Розклад заняття: {group.GetSchedule()}\n");

                bookingService.BookWorkout(client, selectedService, strategy);
            }
            catch (AccessDeniedException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (TrainingNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Сталася невідома помилка: {ex.Message}");
            }
        }
    }
}