
namespace VehicleRentalSystem
{
    public class RentalConfiguration
    {
        public string CompanyName { get; private set; }
        public decimal GSTPercentage { get; private set; }
        public int MaximumRentalDays { get; private set; }
        public decimal DefaultDiscount { get; private set; }

        // Private constructor
        private RentalConfiguration()
        {
            CompanyName = "Rashmi Vehicle Rentals";
            GSTPercentage = Vehicle.GST_RATE;
            MaximumRentalDays = Vehicle.MAX_RENTAL_DAYS;
            DefaultDiscount = 10m;
        }

        // Static factory method
        public static RentalConfiguration CreateConfiguration()
        {
            return new RentalConfiguration();
        }

        public void DisplayConfiguration()
        {
            System.Console.WriteLine("\n===== RENTAL CONFIGURATION =====");
            System.Console.WriteLine($"Company Name: {CompanyName}");
            System.Console.WriteLine($"GST Percentage: {GSTPercentage}%");
            System.Console.WriteLine($"Maximum Rental Days: {MaximumRentalDays}");
            System.Console.WriteLine($"Default Discount: {DefaultDiscount}%");
            System.Console.WriteLine("================================");
        }
    }
}
