
using System;

namespace CourierManagement.Models
{
    public class RecordDemo
    {
        public static void Demonstrate()
        {
            Console.WriteLine("\n===== RECORD DEMONSTRATION =====");

            Customer customer1 = new Customer(
                1,
                "Rashmi",
                "rashmi@gmail.com",
                "9985762333",
                "Vijayawada"
            );

            Customer customer2 = new Customer(
                1,
                "Rashmi",
                "rashmi@gmail.com",
                "9985762333",
                "Vijayawada"
            );

            // Value equality
            Console.WriteLine(
                "Are both customers equal? " +
                (customer1 == customer2)
            );

            // ToString()
            Console.WriteLine("\nCustomer Details:");
            Console.WriteLine(customer1.ToString());

            // with expression
            Customer updatedCustomer = customer1 with
            {
                Address = "Guntur"
            };

            Console.WriteLine("\nOriginal Customer:");
            Console.WriteLine(customer1);

            Console.WriteLine("\nUpdated Customer:");
            Console.WriteLine(updatedCustomer);

            // Original record remains unchanged
            Console.WriteLine(
                "\nOriginal record remains unchanged: " +
                customer1.Address
            );

            Console.WriteLine("===============================\n");
        }
    }
}
