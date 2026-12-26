namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        public static string GetString(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? string.Empty;
        }

        public static int GetInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
        }

        public static double GetDouble(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out double value))
                {
                    return value;
                }

                Console.WriteLine("Invalid input! Please enter a valid decimal number.");
            }
        }

        public static decimal GetDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                {
                    return value;
                }

                Console.WriteLine("Invalid input! Please enter a valid amount.");
            }
        }
    }
}