using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Rental_System
{
    public class Car:Vehicle
    {
        private int numPassengers;
        public int NumPassengers
        {
            get; set;
        }

        public Car(string make, string model,int year, float dailyRate,int numPassengers): base(make,model,year,dailyRate)
        {
            NumPassengers = numPassengers;
        }
 
        public override double CalculateRentalCost(int days)
        {
            return DailyRate * days;
        }

        public override string GetDescription()
        {
            return $"{Year} {Make} {Model} ({NumPassengers} passengers) - RM {DailyRate:F2}/day";
        }
    }

    public class Motorcycle : Vehicle
    {
        private bool hasSidecar;

        public Motorcycle(string make, string model, int year, float dailyRate, bool hasSideCar)
        : base(make, model, year, dailyRate)
        {

        }

        public override double CalculateRentalCost(int days)
        {
            double cost = DailyRate * days;

            if (!hasSidecar)
                cost *= 0.9; // 10% discount

            return cost;
        }

        public override string GetDescription()
        {
            string sideCarInfo;
            if (hasSidecar )
                sideCarInfo = "with sidecar";
            else
                sideCarInfo = "no sidecar";
            return $"{Year} {Make} {Model} ({sideCarInfo}) - RM {DailyRate:F2}/day";
        }


    }

    public class Truck : Vehicle
    {
        private double payloadTons;
        public double PayLoadTons
        {
            get { return payloadTons; }
            set { payloadTons = value; }
        }

        public Truck(string make, string model, int year, float dailyRate,double payLoadTons)
        : base(make, model, year, dailyRate)
        {
            PayLoadTons = payLoadTons;
        }

        public override double CalculateRentalCost(int days)
        {
            double surcharge = 30 * payloadTons * days;
            return (DailyRate * days) + surcharge;
        }

        public override string GetDescription()
        {
            return $"{Year} {Make} {Model} ({PayLoadTons}) - RM {DailyRate:F2}/day";
        }
    }
}
