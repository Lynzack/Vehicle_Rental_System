using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Rental_System
{
    public abstract class Vehicle
    {
        private string make;
        private string model;
        private int year;
        private float dailyRate;

        public string Make { get; set; }
        public string Model { get; set; }

        public int Year { get { return year; } set { year = value; } }
        public float DailyRate
        {
            get { return dailyRate; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Daily rate must be greater than 0.");
                dailyRate = value;
            }
        }

        public Vehicle (string make, string model, int year, float dailyRate)
        {
            Make = make;
            Model = model;
            Year = year;
            DailyRate = dailyRate;
        }

        public abstract double CalculateRentalCost(int days);
  

        public virtual string GetDescription()
        {
            return $"{Year} {Make} {Model} - RM{DailyRate}/day";

        }

    }
}
