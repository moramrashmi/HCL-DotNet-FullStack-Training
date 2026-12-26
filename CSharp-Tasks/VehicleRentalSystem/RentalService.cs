
using System;
using System.Collections.Generic;
using System.Linq;

namespace VehicleRentalSystem
{
    public class RentalService
    {
        private readonly List<Vehicle> vehicles;
        private readonly List<Customer> customers;
        private readonly List<Rental> bookings;

        private int nextBookingId = 1;

        public RentalService()
        {
            vehicles = new List<Vehicle>();
            customers = new List<Customer>();
            bookings = new List<Rental>();
        }

        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
            Console.WriteLine("Vehicle added successfully!");
        }

        public void DisplayAllVehicles()
        {
            if (vehicles.Count == 0)
            {
                Console.WriteLine("No vehicles available.");
                return;
            }

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayVehicleDetails();
                Console.WriteLine("-------------------------");
            }
        }

        public void DisplayAvailableVehicles()
        {
            var availableVehicles = vehicles
                .Where(v => v.isAvailable)
                .ToList();

            if (availableVehicles.Count == 0)
            {
                Console.WriteLine("No available vehicles.");
                return;
            }

            foreach (Vehicle vehicle in availableVehicles)
            {
                vehicle.DisplayVehicleDetails();
                Console.WriteLine("-------------------------");
            }
        }

        // Search Vehicle by ID
        public Vehicle? SearchVehicle(int vehicleId)
        {
            return vehicles.FirstOrDefault(
                v => v.VehicleId == vehicleId);
        }

        // Search Vehicle by Name
        public Vehicle? SearchVehicle(string vehicleName)
        {
            return vehicles.FirstOrDefault(
                v => v.VehicleName.Equals(
                    vehicleName,
                    StringComparison.OrdinalIgnoreCase));
        }

        // Search Vehicle by Rental Price
        public List<Vehicle> SearchVehicle(decimal rentalPrice)
        {
            return vehicles
                .Where(v => v.RentalPricePerDay <= rentalPrice)
                .ToList();
        }

        // Register Customer
        public void RegisterCustomer(Customer customer)
        {
            customers.Add(customer);
            Console.WriteLine("Customer registered successfully!");
        }

        // Find Customer by Phone
        public Customer? FindCustomer(string phoneNumber)
        {
            return customers.FirstOrDefault(
                c => c.PhoneNumber == phoneNumber);
        }

        // Book Vehicle
        public Rental? BookVehicle(
            int vehicleId,
            Customer customer,
            int rentalDays,
            decimal additionalCharges = 0,
            decimal discountPercentage = 10)
        {
            Vehicle? vehicle = SearchVehicle(vehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found!");
                return null;
            }

            if (!vehicle.isAvailable)
            {
                Console.WriteLine("Vehicle is already booked!");
                return null;
            }

            if (!Vehicle.ValidateRentalDays(rentalDays))
            {
                Console.WriteLine("Invalid rental days!");
                return null;
            }

            if (customer == null)
            {
                Console.WriteLine("Customer not found!");
                return null;
            }

            Rental rental = new Rental(
                nextBookingId++,
                customer,
                vehicle,
                rentalDays,
                additionalCharges,
                discountPercentage);

            vehicle.RentVehicle();

            bookings.Add(rental);

            Vehicle.totalBookings++;
            Vehicle.totalRevenue += rental.FinalRentalAmount;

            Console.WriteLine("\nVehicle booked successfully!");
            rental.DisplayBookingDetails();

            return rental;
        }

        // Return Vehicle
        public void ReturnVehicle(int bookingId)
        {
            Rental? rental = bookings.FirstOrDefault(
                b => b.BookingId == bookingId);

            if (rental == null)
            {
                Console.WriteLine("Booking not found!");
                return;
            }

            if (rental.IsReturned)
            {
                Console.WriteLine("Vehicle already returned!");
                return;
            }

            rental.Vehicle.ReturnVehicle();
            rental.IsReturned = true;

            Console.WriteLine("Vehicle returned successfully!");
        }

        // Calculate Bill - 1 parameter
        public decimal CalculateBill(decimal amount)
        {
            return amount;
        }

        // Calculate Bill - 2 parameters
        public decimal CalculateBill(decimal dailyPrice, int days)
        {
            return dailyPrice * days;
        }

        // Calculate Bill - 3 parameters
        public decimal CalculateBill(
            decimal dailyPrice,
            int days,
            decimal additionalCharges)
        {
            return (dailyPrice * days) + additionalCharges;
        }

        // Display Booking - int, string
        public void DisplayBooking(int bookingId, string customerName)
        {
            Rental? rental = bookings.FirstOrDefault(
                b => b.BookingId == bookingId &&
                b.Customer.CustomerName.Equals(
                    customerName,
                    StringComparison.OrdinalIgnoreCase));

            if (rental != null)
                rental.DisplayBookingDetails();
            else
                Console.WriteLine("Booking not found!");
        }

        // Display Booking - string, int
        public void DisplayBooking(string customerName, int bookingId)
        {
            DisplayBooking(bookingId, customerName);
        }

        // Static method overloading
        public static decimal CalculateServiceCharge(decimal amount)
        {
            return amount * 0.05m;
        }

        public static decimal CalculateServiceCharge(
            decimal amount,
            decimal percentage)
        {
            return amount * percentage / 100;
        }

        // Display Booking History
        public void DisplayBookingHistory()
        {
            if (bookings.Count == 0)
            {
                Console.WriteLine("No booking history available.");
                return;
            }

            foreach (Rental rental in bookings)
            {
                rental.DisplayBookingDetails();
            }
        }

        public void DisplayCompanyStatistics()
        {
            Vehicle.DisplayStatistics();
        }

        public int GetVehicleCount()
        {
            return vehicles.Count;
        }

        public List<Vehicle> GetAllVehicles()
        {
            return vehicles;
        }

        public List<Customer> GetAllCustomers()
        {
            return customers;
        }
    }
}
