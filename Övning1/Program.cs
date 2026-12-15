
using System;

namespace Övning1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Registry registry = new Registry();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- PERSONALREGISTER ---");
                Console.WriteLine("1. Lägg till anställd");
                Console.WriteLine("2. Visa anställda");
                Console.WriteLine("3. Avsluta");
                Console.Write("Mata in siffra: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Namn: ");
                    string name = Console.ReadLine();

                    Console.Write("Lön: ");
                    decimal salary = Convert.ToDecimal(Console.ReadLine());

                    Employee employee = new Employee(name, salary);
                    registry.AddEmployee(employee);

                    Console.WriteLine("Anställd tillagd");
                }
                else if (choice == "2")
                {
                    registry.ShowEmployees();
                }
                else if (choice == "3")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Felaktig siffra");
                }
            }
        }
    }
}
