
using System;

namespace VehicleRentalSystem
{
    public class Rental
    {
        public int BookingId { get; set; }
        public Customer Customer { get; set; }
        public Vehicle Vehicle { get; set; }
        public int RentalDays { get; set; }

        public decimal BaseRentalAmount { get; set; }
        public decimal AdditionalCharges { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal FinalRentalAmount { get; set; }

        public DateTime BookingDate { get; set; }
        public bool IsReturned { get; set; }

        public Rental(
            int bookingId,
            Customer customer,
            Vehicle vehicle,
            int rentalDays,
            decimal additionalCharges = 0,
            decimal discountPercentage = 0)
        {
            BookingId = bookingId;
            Customer = customer;
            Vehicle = vehicle;
            RentalDays = rentalDays;
            BookingDate = DateTime.Now;
            IsReturned = false;

            AdditionalCharges = additionalCharges;
            DiscountPercentage = discountPercentage;

            // Base rental amount
            BaseRentalAmount = vehicle.RentalPricePerDay * rentalDays;

            // Vehicle-specific charges from overridden method
            decimal vehicleCharge =
                vehicle.CalculateRental(rentalDays) - BaseRentalAmount;

            AdditionalCharges += vehicleCharge;

            // Discount calculation
            decimal subtotal = BaseRentalAmount + AdditionalCharges;

            DiscountAmount =
                subtotal * DiscountPercentage / 100;

            // GST calculation
            TaxableAmount = subtotal - DiscountAmount;

            GSTAmount =
                TaxableAmount * Vehicle.GST_RATE / 100;

            // Final amount
            FinalRentalAmount = TaxableAmount + GSTAmount;
        }

        public void DisplayBookingDetails()
        {
            Console.WriteLine("\n========== RENTAL BILL ==========");
            Console.WriteLine($"Booking ID: {BookingId}");
            Console.WriteLine($"Customer Name: {Customer.CustomerName}");
            Console.WriteLine($"Vehicle: {Vehicle.VehicleName}");
            Console.WriteLine($"Registration Number: {Vehicle.RegistrationNumber}");
            Console.WriteLine($"Rental Days: {RentalDays}");
            Console.WriteLine($"Booking Date: {BookingDate}");

            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Base Rental Amount: Rs.{BaseRentalAmount}");
            Console.WriteLine($"Additional Charges: Rs.{AdditionalCharges}");
            Console.WriteLine($"Subtotal: Rs.{BaseRentalAmount + AdditionalCharges}");
            Console.WriteLine($"Discount ({DiscountPercentage}%): Rs.{DiscountAmount}");
            Console.WriteLine($"Taxable Amount: Rs.{TaxableAmount}");
            Console.WriteLine($"GST (18%): Rs.{GSTAmount}");
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"FINAL AMOUNT: Rs.{FinalRentalAmount}");
            Console.WriteLine($"Booking Status: {(IsReturned ? "Returned" : "Active")}");
            Console.WriteLine("=================================");
        }
    }
}
