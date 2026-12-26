
using System;
using System.Collections.Generic;

namespace VehicleRentalSystem
{
    internal class Program
    {
        static RentalService service = new RentalService();

        static void Main(string[] args)
        {
            RentalConfiguration configuration =
                RentalConfiguration.CreateConfiguration();

            configuration.DisplayConfiguration();

            AddSampleVehicles();

            int choice;

            do
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("   VEHICLE RENTAL MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. Display All Vehicles");
                Console.WriteLine("3. Display Available Vehicles");
                Console.WriteLine("4. Register Customer");
                Console.WriteLine("5. Search Vehicle");
                Console.WriteLine("6. Book Vehicle");
                Console.WriteLine("7. Return Vehicle");
                Console.WriteLine("8. Calculate Rental Bill");
                Console.WriteLine("9. Display Booking History");
                Console.WriteLine("10. Display Company Statistics");
                Console.WriteLine("11. Demonstrate C# Concepts");
                Console.WriteLine("0. Exit");
                Console.WriteLine("==================================");

                choice = ReadInt("Enter your choice: ");

                switch (choice)
                {
                    case 1:
                        AddVehicle();
                        break;
                    case 2:
                        service.DisplayAllVehicles();
                        break;
                    case 3:
                        service.DisplayAvailableVehicles();
                        break;
                    case 4:
                        RegisterCustomer();
                        break;
                    case 5:
                        SearchVehicle();
                        break;
                    case 6:
                        BookVehicle();
                        break;
                    case 7:
                        ReturnVehicle();
                        break;
                    case 8:
                        CalculateRentalBill();
                        break;
                    case 9:
                        service.DisplayBookingHistory();
                        break;
                    case 10:
                        service.DisplayCompanyStatistics();
                        break;
                    case 11:
                        DemonstrateConcepts();
                        break;
                    case 0:
                        Console.WriteLine(
                            "Thank you for using Vehicle Rental System!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 0);
        }

        // Sample Vehicles
        static void AddSampleVehicles()
        {
            service.AddVehicle(new Car(
                1, "Swift", 1500m, "AP01AB1234",
                "White", 5, "Petrol", true));

            service.AddVehicle(new Car(
                2, "Hyundai i20", 1800m, "AP01CD5678",
                "Red", 5, "Diesel", true));

            service.AddVehicle(new Bike(
                3, "Royal Enfield", 800m, "AP02EF1234",
                "Black", 350, true, 35m));

            service.AddVehicle(new Bike(
                4, "Honda Shine", 500m, "AP02GH5678",
                "Blue", 125, true, 55m));

            service.AddVehicle(new Truck(
                5, "Tata Truck", 4000m, "AP03IJ1234",
                "Yellow", 10m, 10, 15m));

            service.AddVehicle(new Truck(
                6, "Ashok Leyland", 5000m, "AP03KL5678",
                "White", 15m, 12, 20m));
        }

        // Add Vehicle
        static void AddVehicle()
        {
            Console.WriteLine("\n1. Car");
            Console.WriteLine("2. Bike");
            Console.WriteLine("3. Truck");

            int type = ReadInt("Select vehicle type: ");
            int id = ReadInt("Enter Vehicle ID: ");

            Console.Write("Enter Vehicle Name: ");
            string name = Console.ReadLine() ?? "Unknown";

            decimal price = ReadDecimal("Enter Daily Rental Price: ");

            Console.Write("Enter Registration Number: ");
            string registration = Console.ReadLine() ?? "";

            Console.Write("Enter Vehicle Color: ");
            string color = Console.ReadLine() ?? "";

            Vehicle? vehicle = null;

            switch (type)
            {
                case 1:
                    int seats = ReadInt("Enter Number of Seats: ");

                    Console.Write("Enter Fuel Type: ");
                    string fuel = Console.ReadLine() ?? "";

                    bool ac = ReadYesNo("Is AC Available? (y/n): ");

                    vehicle = new Car(
                        id, name, price, registration,
                        color, seats, fuel, ac);
                    break;

                case 2:
                    int engine = ReadInt("Enter Engine Capacity: ");

                    bool helmet = ReadYesNo(
                        "Helmet Available? (y/n): ");

                    decimal mileage = ReadDecimal("Enter Mileage: ");

                    vehicle = new Bike(
                        id, name, price, registration,
                        color, engine, helmet, mileage);
                    break;

                case 3:
                    decimal capacity = ReadDecimal(
                        "Enter Loading Capacity: ");

                    int wheels = ReadInt("Enter Number of Wheels: ");

                    decimal maximumLoad = ReadDecimal(
                        "Enter Maximum Load: ");

                    vehicle = new Truck(
                        id, name, price, registration,
                        color, capacity, wheels, maximumLoad);
                    break;

                default:
                    Console.WriteLine("Invalid vehicle type!");
                    return;
            }

            if (vehicle != null)
                service.AddVehicle(vehicle);
        }

        // Register Customer
        static void RegisterCustomer()
        {
            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            int age = ReadInt("Enter Age: ");

            Console.Write("Enter City: ");
            string city = Console.ReadLine() ?? "";

            Customer customer = Customer.RegisterCustomer(
                name, email, phone, age, city);

            Console.Write("Set 4-digit Customer PIN: ");
            customer.CustomerPin = Console.ReadLine() ?? "";

            service.RegisterCustomer(customer);
        }

        // Search Vehicle
        static void SearchVehicle()
        {
            Console.WriteLine("\n1. Search by ID");
            Console.WriteLine("2. Search by Name");
            Console.WriteLine("3. Search by Maximum Daily Price");

            int choice = ReadInt("Select search option: ");

            if (choice == 1)
            {
                int id = ReadInt("Enter Vehicle ID: ");

                Vehicle? vehicle = service.SearchVehicle(id);

                if (vehicle != null)
                    vehicle.DisplayVehicleDetails();
                else
                    Console.WriteLine("Vehicle not found!");
            }
            else if (choice == 2)
            {
                Console.Write("Enter Vehicle Name: ");
                string name = Console.ReadLine() ?? "";

                Vehicle? vehicle = service.SearchVehicle(name);

                if (vehicle != null)
                    vehicle.DisplayVehicleDetails();
                else
                    Console.WriteLine("Vehicle not found!");
            }
            else if (choice == 3)
            {
                decimal price = ReadDecimal(
                    "Enter Maximum Daily Price: ");

                List<Vehicle> results =
                    service.SearchVehicle(price);

                if (results.Count == 0)
                    Console.WriteLine("No matching vehicles found.");

                foreach (Vehicle vehicle in results)
                    vehicle.DisplayVehicleDetails();
            }
            else
            {
                Console.WriteLine("Invalid search option!");
            }
        }

        // Book Vehicle
        static void BookVehicle()
        {
            int id = ReadInt("Enter Vehicle ID: ");

            Console.Write("Enter Customer Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Customer? customer = service.FindCustomer(phone);

            if (customer == null)
            {
                Console.WriteLine(
                    "Customer not found! Please register first.");
                return;
            }

            int days = ReadInt("Enter Rental Days: ");

            decimal additional = ReadDecimal(
                "Enter Additional Charges (0 if none): ");

            decimal discount = ReadDecimal(
                "Enter Discount Percentage (0-100): ");

            if (discount < 0 || discount > 100)
            {
                Console.WriteLine("Invalid discount percentage!");
                return;
            }

            service.BookVehicle(
                id, customer, days, additional, discount);
        }

        // Return Vehicle
        static void ReturnVehicle()
        {
            int bookingId = ReadInt("Enter Booking ID: ");
            service.ReturnVehicle(bookingId);
        }

        // Calculate Rental Bill
        static void CalculateRentalBill()
        {
            decimal price = ReadDecimal("Enter Daily Rental Price: ");
            int days = ReadInt("Enter Rental Days: ");

            if (!Vehicle.ValidateRentalDays(days))
            {
                Console.WriteLine("Invalid rental days!");
                return;
            }

            decimal additional = ReadDecimal(
                "Enter Additional Charges: ");

            decimal subtotal = service.CalculateBill(
                price, days, additional);

            decimal discount = ReadDecimal(
                "Enter Discount Percentage: ");

            if (discount < 0 || discount > 100)
            {
                Console.WriteLine("Invalid discount!");
                return;
            }

            decimal discountAmount = subtotal * discount / 100;
            decimal taxableAmount = subtotal - discountAmount;

            Vehicle.CalculateRentalBill(
                taxableAmount,
                1,
                out decimal baseAmount,
                out decimal gst,
                out decimal finalAmount);

            Console.WriteLine("\n========== RENTAL ESTIMATE ==========");
            Console.WriteLine($"Subtotal: Rs.{subtotal}");
            Console.WriteLine($"Discount: Rs.{discountAmount}");
            Console.WriteLine($"Taxable Amount: Rs.{baseAmount}");
            Console.WriteLine($"GST: Rs.{gst}");
            Console.WriteLine($"Final Amount: Rs.{finalAmount}");
            Console.WriteLine("=====================================");
        }

        // Demonstrate C# Concepts
        static void DemonstrateConcepts()
        {
            Console.WriteLine("\n===== C# CONCEPT DEMONSTRATIONS =====");

            // Parameterless constructor
            Vehicle defaultVehicle = new Vehicle();

            // Copy constructor
            Vehicle copiedVehicle = new Vehicle(defaultVehicle);

            // in parameter
            decimal price = 1500m;
            Vehicle.DisplayRentalPrice(in price);

            // params parameter
            decimal charges =
                Vehicle.CalculateTotalAdditionalCharges(
                    100m, 200m, 300m);

            Console.WriteLine(
                $"Additional Charges: Rs.{charges}");

            // Method overloading
            Console.WriteLine(service.CalculateBill(500m));
            Console.WriteLine(service.CalculateBill(500m, 3));
            Console.WriteLine(
                service.CalculateBill(500m, 3, 200m));

            // Static method overloading
            Console.WriteLine(
                RentalService.CalculateServiceCharge(1000m));

            Console.WriteLine(
                RentalService.CalculateServiceCharge(1000m, 10m));

            // DisplayBooking overloading
            service.DisplayBooking(1, "Demo Customer");
            service.DisplayBooking("Demo Customer", 1);

            // Implicit type casting
            byte smallNumber = 10;
            int integerNumber = smallNumber;
            long longNumber = integerNumber;
            double doubleNumber = integerNumber;

            Console.WriteLine($"Implicit Casting: {doubleNumber}");

            // Explicit type casting
            double decimalNumber = 99.99;
            int convertedNumber = (int)decimalNumber;

            Console.WriteLine($"Explicit Casting: {convertedNumber}");

            // Upcasting
            Vehicle upcastVehicle = new Car(
                100, "Demo Car", 1500m, "DEMO100",
                "White", 5, "Petrol", true);

            upcastVehicle.DisplayVehicleDetails();

            // Downcasting
            if (upcastVehicle is Car car)
            {
                Console.WriteLine(
                    $"Downcasting: {car.NumberOfSeats} seats");
            }

            // Named arguments
            Customer demoCustomer = Customer.RegisterCustomer(
                "Demo Customer",
                "demo@gmail.com",
                "9876543210",
                25,
                "Vijayawada");

            Console.WriteLine(
                $"Customer: {demoCustomer.CustomerName}");

            Vehicle.DisplayCompanyDetails();

            Console.WriteLine("Concept demonstrations completed.");
        }

        // Read Integer
        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Enter a valid whole number.");
            }
        }

        // Read Decimal
        static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(
                    Console.ReadLine(), out decimal value))
                    return value;

                Console.WriteLine("Enter a valid amount.");
            }
        }

        // Read Yes or No
        static bool ReadYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);

                string answer = (Console.ReadLine() ?? "")
                    .Trim()
                    .ToLower();

                if (answer == "y" || answer == "yes")
                    return true;

                if (answer == "n" || answer == "no")
                    return false;

                Console.WriteLine("Enter y or n.");
            }
        }
    }
}
