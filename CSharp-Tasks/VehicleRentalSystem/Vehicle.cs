
using System;

namespace VehicleRentalSystem
{
    public class Vehicle
    {
        // Instance Fields
        private int vehicleId;
        public string vehicleName;
        public string registrationNumber = "NOT-ASSIGNED";
        private decimal rentalPricePerDay;
        public bool isAvailable;

        // Static Fields
        public static string companyName;
        public static int totalVehicles;
        public static int totalBookings;
        public static decimal totalRevenue;

        // Constant Fields
        public const decimal GST_RATE = 18m;
        public const int MAX_RENTAL_DAYS = 30;

        // Readonly Field
        public readonly DateTime registrationDate;

        // Read-Write Property
        public decimal RentalPricePerDay
        {
            get { return rentalPricePerDay; }
            set
            {
                if (value > 0)
                {
                    rentalPricePerDay = value;
                }
                else
                {
                    Console.WriteLine(
                        "Rental price must be greater than zero!");
                }
            }
        }

        // Read-Only Property
        public int VehicleId
        {
            get { return vehicleId; }
        }

        // Auto-Implemented Properties
        public string VehicleName { get; set; } = "Unknown";
        public string VehicleColor { get; set; } = "Not Specified";

        // Init-Only Property
        public string RegistrationNumber { get; init; } = "NOT-ASSIGNED";

        // Computed Properties
        public int RentalDays { get; set; }

        public decimal TotalRentalAmount =>
            RentalPricePerDay * RentalDays;

        public decimal GSTAmount =>
            TotalRentalAmount * GST_RATE / 100;

        // Static Constructor
        static Vehicle()
        {
            companyName = "Rashmi Vehicle Rentals";
            totalVehicles = 0;
            totalBookings = 0;
            totalRevenue = 0;

            Console.WriteLine("Vehicle class initialized!");
        }

        // Parameterless Constructor
        public Vehicle() : this(0, "Unknown", 1000m)
        {
            Console.WriteLine(
                "Parameterless constructor executed.");
        }

        // Two-Parameter Constructor
        public Vehicle(int vehicleId, string vehicleName)
            : this(vehicleId, vehicleName, 1000m)
        {
            Console.WriteLine(
                "Two-parameter constructor executed.");
        }

        // Three-Parameter Constructor
        public Vehicle(
            int vehicleId,
            string vehicleName,
            decimal rentalPricePerDay)
        {
            this.vehicleId = vehicleId;
            this.vehicleName = vehicleName;
            this.registrationNumber = "NOT-ASSIGNED";

            this.RentalPricePerDay = rentalPricePerDay;

            this.registrationDate = DateTime.Now;
            this.isAvailable = true;

            VehicleName = vehicleName;
            VehicleColor = "Not Specified";
            RegistrationNumber = "NOT-ASSIGNED";

            totalVehicles++;

            Console.WriteLine(
                "Three-parameter constructor executed.");
        }

        // Copy Constructor
        public Vehicle(Vehicle existingVehicle)
            : this(
                totalVehicles + 1,
                existingVehicle.vehicleName,
                existingVehicle.RentalPricePerDay)
        {
            VehicleColor = existingVehicle.VehicleColor;

            Console.WriteLine("Copy constructor executed.");
        }

        // Display Vehicle Details
        public virtual void DisplayVehicleDetails()
        {
            Console.WriteLine("\n----- VEHICLE DETAILS -----");
            Console.WriteLine($"Vehicle ID: {VehicleId}");
            Console.WriteLine($"Vehicle Name: {VehicleName}");
            Console.WriteLine($"Registration: {RegistrationNumber}");
            Console.WriteLine($"Color: {VehicleColor}");
            Console.WriteLine(
                $"Rental Price: Rs.{RentalPricePerDay}");
            Console.WriteLine($"Available: {isAvailable}");
            Console.WriteLine(
                $"Registration Date: {registrationDate}");
        }

        // Virtual Method
        public virtual decimal CalculateRental(int days)
        {
            return RentalPricePerDay * days;
        }

        // Rent Vehicle
        public void RentVehicle()
        {
            if (isAvailable)
            {
                isAvailable = false;
                Console.WriteLine("Vehicle rented successfully!");
            }
            else
            {
                Console.WriteLine("Vehicle is not available!");
            }
        }

        // Return Vehicle
        public void ReturnVehicle()
        {
            isAvailable = true;
            Console.WriteLine("Vehicle returned successfully!");
        }

        // Calculate Rental
        public decimal CalculateRentalAmount(int days)
        {
            return CalculateRental(days);
        }

        // Update Rental Price
        public void UpdateRentalPrice(decimal price)
        {
            RentalPricePerDay = price;
        }

        // Static Method - Company Details
        public static void DisplayCompanyDetails()
        {
            Console.WriteLine($"Company: {companyName}");
            Console.WriteLine($"GST Rate: {GST_RATE}%");
        }

        // Static Method - Statistics
        public static void DisplayStatistics()
        {
            Console.WriteLine("\n----- COMPANY STATISTICS -----");
            Console.WriteLine($"Total Vehicles: {totalVehicles}");
            Console.WriteLine($"Total Bookings: {totalBookings}");
            Console.WriteLine($"Total Revenue: Rs.{totalRevenue}");
        }

        // Static Method - Calculate GST
        public static decimal CalculateGST(decimal amount)
        {
            return amount * GST_RATE / 100;
        }

        // Static Method - Validate Rental Days
        public static bool ValidateRentalDays(int days)
        {
            return days > 0 && days <= MAX_RENTAL_DAYS;
        }

        // Out Parameters
        public static void CalculateRentalBill(
            decimal price,
            int days,
            out decimal baseAmount,
            out decimal gstAmount,
            out decimal finalAmount)
        {
            baseAmount = price * days;
            gstAmount = CalculateGST(baseAmount);
            finalAmount = baseAmount + gstAmount;
        }

        // In Parameter
        public static void DisplayRentalPrice(in decimal price)
        {
            Console.WriteLine($"Rental Price: Rs.{price}");
        }

        // Named Arguments
        public static void RegisterCustomer(
            string customerName,
            string email,
            string phoneNumber,
            int age,
            string city)
        {
            Console.WriteLine("\nCustomer Registered!");
            Console.WriteLine($"Name: {customerName}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Phone: {phoneNumber}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"City: {city}");
        }

        // Params Parameter
        public static decimal CalculateTotalAdditionalCharges(
            params decimal[] charges)
        {
            decimal total = 0;

            foreach (decimal charge in charges)
            {
                total += charge;
            }

            return total;
        }

        // Optional Parameters
        public static void BookVehicle(
            int vehicleId,
            string customerName,
            int rentalDays = 1,
            bool insuranceRequired = false,
            decimal discountPercentage = 0)
        {
            Console.WriteLine("\nBooking Information");
            Console.WriteLine($"Vehicle ID: {vehicleId}");
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Days: {rentalDays}");
            Console.WriteLine($"Insurance: {insuranceRequired}");
            Console.WriteLine($"Discount: {discountPercentage}%");
        }
    }
}
