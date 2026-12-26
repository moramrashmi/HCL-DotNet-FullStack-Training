
using System;
using System.IO;

namespace CourierManagement.Utilities
{
    public class ExceptionDemo
    {
        public static void Demonstrate()
        {
            Console.WriteLine("\n===== EXCEPTION HANDLING DEMONSTRATION =====");

            // 1. FormatException
            try
            {
                int number = int.Parse("Hello");
            }
            catch (FormatException)
            {
                Console.WriteLine("1. FormatException handled!");
            }

            // 2. OverflowException
            try
            {
                checked
                {
                    int number = int.MaxValue;
                    number++;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("2. OverflowException handled!");
            }

            // 3. DivideByZeroException
            try
            {
                int divisor = 0;
                int result = 10 / divisor;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("3. DivideByZeroException handled!");
            }

            // 4. NullReferenceException
            try
            {
                string? name = null;
                Console.WriteLine(name!.Length);
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("4. NullReferenceException handled!");
            }

            // 5. IndexOutOfRangeException
            try
            {
                int[] numbers = { 10, 20, 30 };
                Console.WriteLine(numbers[5]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("5. IndexOutOfRangeException handled!");
            }

            // 6. FileNotFoundException
            try
            {
                File.ReadAllText("MissingFile.txt");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("6. FileNotFoundException handled!");
            }

            // 7. ArgumentException
            try
            {
                throw new ArgumentException("Invalid argument provided.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("7. ArgumentException handled!");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("\nFinally block executed!");
            }
            try
{
    int age = -5;

    if (age < 0)
    {
        throw new ArgumentException("Age cannot be negative.");
    }
}
catch (ArgumentException ex) when (ex.Message.Contains("negative"))
{
    Console.WriteLine("Exception Filter handled: " + ex.Message);
}

            Console.WriteLine("============================================\n");
        }
    }
}
