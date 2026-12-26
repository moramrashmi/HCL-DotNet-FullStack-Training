
using System;
using Microsoft.CSharp.RuntimeBinder;

namespace CourierManagement.Models
{
    public class DynamicDemo
    {
        public static void DisplayTrackingInformation(dynamic info)
        {
            Console.WriteLine("\nTracking Information:");
            Console.WriteLine("Value: " + info);
            Console.WriteLine("Runtime Type: " + info.GetType());
        }

        public static void Demonstrate()
        {
            Console.WriteLine("\n===== DYNAMIC DEMONSTRATION =====");

            // Dynamic accepts different data types
            dynamic data = 100;
            Console.WriteLine("Integer: " + data);

            data = "Courier Management";
            Console.WriteLine("String: " + data);

            data = true;
            Console.WriteLine("Boolean: " + data);

            TrackingDetails tracking = new TrackingDetails(
                "TRK001",
                "Vijayawada",
                "In Transit",
                DateTime.Now
            );

            data = tracking;

            DisplayTrackingInformation(data);

            // var vs dynamic
            var normalValue = 100;
            dynamic dynamicValue = 100;

            Console.WriteLine("\nvar Type: " +
                normalValue.GetType());

            Console.WriteLine("dynamic Type: " +
                dynamicValue.GetType());

            // Runtime binding exception demonstration
            try
            {
                Console.WriteLine(
                    data.InvalidProperty
                );
            }
            catch (RuntimeBinderException ex)
            {
                Console.WriteLine(
                    "\nRuntime Binder Exception handled successfully!"
                );
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("=================================\n");
        }
    }
}
