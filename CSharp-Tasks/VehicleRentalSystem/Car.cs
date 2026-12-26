
using System;

namespace VehicleRentalSystem
{
    public class Car : Vehicle
    {
        // Car-Specific Properties
        public int NumberOfSeats { get; set; }
        public string FuelType { get; set; }
        public bool IsACAvailable { get; set; }

        // Parameterized Constructor using base
        public Car(
            int vehicleId,
            string vehicleName,
            decimal rentalPricePerDay,
            string registrationNumber,
            string vehicleColor,
            int numberOfSeats,
            string fuelType,
            bool isACAvailable)
            : base(vehicleId, vehicleName, rentalPricePerDay)
        {
            RegistrationNumber = registrationNumber;
            VehicleColor = vehicleColor;
            NumberOfSeats = numberOfSeats;
            FuelType = fuelType;
            IsACAvailable = isACAvailable;
        }

        // Override Rental Calculation
        public override decimal CalculateRental(int days)
        {
            decimal baseAmount = base.CalculateRental(days);
            decimal insuranceCharge = 500m;

            return baseAmount + insuranceCharge;
        }

        // Override Vehicle Details
        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();

            Console.WriteLine($"Vehicle Type: Car");
            Console.WriteLine($"Number of Seats: {NumberOfSeats}");
            Console.WriteLine($"Fuel Type: {FuelType}");
            Console.WriteLine(
                $"AC Available: {(IsACAvailable ? "Yes" : "No")}");
        }

        // Car-Specific Method
        public void DisplayCarFeatures()
        {
            Console.WriteLine("Car Features:");
            Console.WriteLine($"Seats: {NumberOfSeats}");
            Console.WriteLine($"Fuel: {FuelType}");
            Console.WriteLine($"AC: {IsACAvailable}");
        }
    }
}
