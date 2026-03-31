using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Rental_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double mostExp = 0;
            Vehicle mostExpStr = null;
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Toyota","Camry", 2022,150,5),
                new Motorcycle("Yamaha", "R15", 2021, 80,false),
                new Truck("Volvo", "FH", 2020, 300, 5)
            };

            foreach(var vehicle in vehicles)
            {
                Console.WriteLine(vehicle.GetDescription());
                Console.WriteLine($"Rental cost for 3 days: {vehicle.CalculateRentalCost(5)}");
                Console.WriteLine();

                if (vehicle.CalculateRentalCost(5)> mostExp)
                {
                    mostExp = vehicle.CalculateRentalCost(5);
                    mostExpStr = vehicle;
                }
            }

            Console.WriteLine($"Most expensive : {mostExpStr.Year} {mostExpStr.Make} {mostExpStr.Model} - RM {mostExp}");

            }

        }
    }

