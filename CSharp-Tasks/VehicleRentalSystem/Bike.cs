
using System;

namespace VehicleRentalSystem
{
    public class Bike : Vehicle
    {
        // Bike-Specific Properties
        public int EngineCapacity { get; set; }
        public bool HelmetAvailable { get; set; }
        public decimal Mileage { get; set; }

        // Parameterized Constructor
        public Bike(
            int vehicleId,
            string vehicleName,
            decimal rentalPricePerDay,
            string registrationNumber,
            string vehicleColor,
            int engineCapacity,
            bool helmetAvailable,
            decimal mileage)
            : base(vehicleId, vehicleName, rentalPricePerDay)
        {
            RegistrationNumber = registrationNumber;
            VehicleColor = vehicleColor;
            EngineCapacity = engineCapacity;
            HelmetAvailable = helmetAvailable;
            Mileage = mileage;
        }

        // Method Overriding
        public override decimal CalculateRental(int days)
        {
            decimal baseAmount = base.CalculateRental(days);
            decimal helmetCharge = 100m;

            return baseAmount + helmetCharge;
        }

        // Display Vehicle Details
        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();

            Console.WriteLine("Vehicle Type: Bike");
            Console.WriteLine($"Engine Capacity: {EngineCapacity} CC");
            Console.WriteLine(
                $"Helmet Available: {(HelmetAvailable ? "Yes" : "No")}");
            Console.WriteLine($"Mileage: {Mileage} KM/L");
        }

        // Bike-Specific Method
        public void DisplayBikeFeatures()
        {
            Console.WriteLine("\nBike Features");
            Console.WriteLine($"Engine: {EngineCapacity} CC");
            Console.WriteLine($"Helmet: {HelmetAvailable}");
            Console.WriteLine($"Mileage: {Mileage} KM/L");
        }
    }
}
