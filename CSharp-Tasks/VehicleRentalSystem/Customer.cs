
using System;

namespace VehicleRentalSystem
{
    public class Customer
    {
        // Auto-Implemented Properties
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string PhoneNumber { get; set; } = "";

        public int Age { get; set; }
        public string City { get; set; } = "";

        // Write-Only Property
        private string customerPin = "";

        public string CustomerPin
        {
            set
            {
                if (value.Length == 4 &&
                    int.TryParse(value, out _))
                {
                    customerPin = value;
                    Console.WriteLine("Customer PIN assigned successfully.");
                }
                else
                {
                    Console.WriteLine(
                        "Invalid PIN! PIN must contain exactly 4 digits.");
                }
            }
        }

        // Parameterless Constructor
        public Customer()
        {
            Console.WriteLine("Customer object created.");
        }

        // Parameterized Constructor
        public Customer(
            string customerName,
            string customerEmail,
            string phoneNumber,
            int age,
            string city)
        {
            CustomerName = customerName;
            CustomerEmail = customerEmail;
            PhoneNumber = phoneNumber;
            Age = age;
            City = city;
        }

        // Display Customer Details
        public void DisplayCustomerDetails()
        {
            Console.WriteLine("\n----- CUSTOMER DETAILS -----");
            Console.WriteLine($"Name: {CustomerName}");
            Console.WriteLine($"Email: {CustomerEmail}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"City: {City}");
            // PIN is intentionally never displayed.
        }

        // Named Arguments Method
        public static Customer RegisterCustomer(
            string customerName,
            string email,
            string phoneNumber,
            int age,
            string city)
        {
            Customer customer = new Customer
            {
                CustomerName = customerName,
                CustomerEmail = email,
                PhoneNumber = phoneNumber,
                Age = age,
                City = city
            };

            Console.WriteLine("Customer registered successfully!");

            return customer;
        }
    }
}
