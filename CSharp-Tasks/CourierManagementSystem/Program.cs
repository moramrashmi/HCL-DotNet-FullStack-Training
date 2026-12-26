
using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Exceptions;
using CourierManagement.Interfaces;
using CourierManagement.Utilities;

namespace CourierManagementSystem
{
    internal class Program
    {
        static Customer[] customers = new Customer[100];
        static Shipment[] shipments = new Shipment[100];
        static TrackingDetails[] trackingDetails = new TrackingDetails[100];

        static int customerCount = 0;
        static int shipmentCount = 0;
        static int trackingCount = 0;

        static ShipmentService shipmentService = new ShipmentService();
        static DeliveryService deliveryService = new DeliveryService();

        static void Main(string[] args)
{
    // Record demonstration
    RecordDemo.Demonstrate();

    // Dynamic demonstration
    DynamicDemo.Demonstrate();
    ExceptionDemo.Demonstrate();

    bool running = true;

    while (running)

            {
                Console.WriteLine("\n===== COURIER MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Register Customer");
                Console.WriteLine("2. Book Domestic Shipment");
                Console.WriteLine("3. Book International Shipment");
                Console.WriteLine("4. Book Express Shipment");
                Console.WriteLine("5. Display All Shipments");
                Console.WriteLine("6. Track Shipment");
                Console.WriteLine("7. Calculate Delivery Charges");
                Console.WriteLine("8. Calculate Package Dimensions");
                Console.WriteLine("9. Update Delivery Status");
                Console.WriteLine("10. Cancel Shipment");
                Console.WriteLine("11. Display Shipment Statistics");
                Console.WriteLine("12. Exit");

                int choice = ReadInt("Enter your choice: ");

                try
                {
                    switch (choice)
                    {
                        case 1:
                            RegisterCustomer();
                            break;

                        case 2:
                            BookDomesticShipment();
                            break;

                        case 3:
                            BookInternationalShipment();
                            break;

                        case 4:
                            BookExpressShipment();
                            break;

                        case 5:
                            DisplayAllShipments();
                            break;

                        case 6:
                            TrackShipment();
                            break;

                        case 7:
                            CalculateDeliveryCharges();
                            break;

                        case 8:
                            CalculatePackageDimensions();
                            break;

                        case 9:
                            UpdateShipmentStatus();
                            break;

                        case 10:
                            CancelShipment();
                            break;

                        case 11:
                            DisplayShipmentStatistics();
                            break;

                        case 12:
                            running = false;
                            Console.WriteLine(
                                "Thank you for using Courier Management System!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
        }

        static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out double value)
                    && double.IsFinite(value))
                    return value;

                Console.WriteLine("Please enter a valid number.");
            }
        }

        static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;

                Console.WriteLine("Please enter a valid amount.");
            }
        }

        static void RegisterCustomer()
        {
            if (customerCount >= customers.Length)
            {
                Console.WriteLine("Customer storage is full.");
                return;
            }

            string name = ReadString("Enter Customer Name: ");
            string email = ReadString("Enter Email: ");
            string phone = ReadString("Enter Phone Number: ");
            string address = ReadString("Enter Address: ");

            Customer customer = new Customer(
                customerCount + 1,
                name,
                email,
                phone,
                address
            );

            customers[customerCount++] = customer;

            Console.WriteLine("\nCustomer registered successfully!");
            Console.WriteLine(customer);
        }

        static void CheckBookingLimit()
        {
            if (shipmentCount >= shipments.Length)
                throw new DeliveryLimitExceededException(
                    "Daily shipment booking limit exceeded.");

            int todayBookings = 0;

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null &&
                    shipment.BookingDate.Date == DateTime.Today)
                {
                    todayBookings++;
                }
            }

            if (todayBookings >= 20)
            {
                throw new DeliveryLimitExceededException(
                    "Daily shipment booking limit exceeded.");
            }
        }

        static Shipment GetShipmentInput()
        {
            CheckBookingLimit();

            string id = $"SHP{shipmentCount + 1:D3}";
            string sender = ReadString("Enter Sender Name: ");
            string receiver = ReadString("Enter Receiver Name: ");
            string source = ReadString("Enter Source: ");
            string destination = ReadString("Enter Destination: ");
            double weight = ReadDouble("Enter Package Weight (kg): ");

            if (weight <= 0 || weight > 50)
                throw new InvalidWeightException(
                    "Package weight must be greater than 0 and not exceed 50 kg.");

            return new Shipment(
                id,
                sender,
                receiver,
                source,
                destination,
                weight
            );
        }

        static (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
            CalculateShipmentBill(
                decimal deliveryCharge,
                decimal insuranceCharge,
                decimal customsCharge)
        {
            decimal subtotal =
                deliveryCharge + insuranceCharge + customsCharge;

            decimal gst = subtotal * 0.18m;

            return (subtotal, gst, subtotal + gst);
        }

        static void DisplayBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            var bill = CalculateShipmentBill(
                deliveryCharge,
                insuranceCharge,
                customsCharge
            );

            Console.WriteLine("\n----- SHIPMENT BILL -----");
            Console.WriteLine($"Delivery Charge: Rs.{deliveryCharge}");
            Console.WriteLine($"Insurance Charge: Rs.{insuranceCharge}");
            Console.WriteLine($"Customs Charge: Rs.{customsCharge}");
            Console.WriteLine($"Subtotal: Rs.{bill.Subtotal}");
            Console.WriteLine($"GST (18%): Rs.{bill.GSTAmount}");
            Console.WriteLine($"Final Amount: Rs.{bill.FinalAmount}");
        }

        static void SaveTracking(Shipment shipment)
        {
            if (trackingCount >= trackingDetails.Length)
                return;

            TrackingDetails details = new TrackingDetails(
                "TRK" + shipment.ShipmentId,
                shipment.Source,
                shipment.DeliveryStatus,
                DateTime.Now
            );

            trackingDetails[trackingCount++] = details;
        }

        static void BookDomesticShipment()
        {
            Shipment input = GetShipmentInput();

            double distance = ReadDouble("Enter Distance (KM): ");
            string state = ReadString("Enter State: ");

            DomesticShipment shipment = new DomesticShipment(
                input.ShipmentId,
                input.SenderName,
                input.ReceiverName,
                input.Source,
                input.Destination,
                input.Weight,
                distance,
                state
            );

            decimal charge = shipment.CalculateDeliveryCharge();

            DisplayBill(charge, 0m, 0m);

            shipments[shipmentCount++] = shipment;
            SaveTracking(shipment);

            Console.WriteLine("\nDomestic shipment booked successfully!");
            shipment.DisplayShipmentDetails();
        }

        static void BookInternationalShipment()
        {
            Shipment input = GetShipmentInput();

            string country = ReadString("Enter Destination Country: ");
            decimal customs = ReadDecimal("Enter Customs Charge: ");
            decimal internationalCharge =
                ReadDecimal("Enter International Shipping Charge: ");

            if (string.IsNullOrWhiteSpace(country))
                throw new InvalidDestinationException(
                    "Please provide a valid shipment destination.");

            InternationalShipment shipment = new InternationalShipment(
                input.ShipmentId,
                input.SenderName,
                input.ReceiverName,
                input.Source,
                input.Destination,
                input.Weight,
                country,
                customs,
                internationalCharge
            );

            decimal insurance = shipment.CalculateInsurance();

            // International shipping charge is included in delivery charge.
            // Customs is added separately in the bill.
            DisplayBill(
                shipment.CalculateDeliveryCharge(),
                insurance,
                customs
            );

            shipments[shipmentCount++] = shipment;
            SaveTracking(shipment);

            Console.WriteLine("\nInternational shipment booked successfully!");
            shipment.DisplayShipmentDetails();
            shipment.DisplayInsuranceDetails();
        }

        static void BookExpressShipment()
        {
            Shipment input = GetShipmentInput();

            double distance = ReadDouble("Enter Distance (KM): ");
            string state = ReadString("Enter State: ");
            string priority = ReadString("Enter Priority Level: ");
            int hours = ReadInt("Expected Delivery Hours: ");

            ExpressShipment shipment = new ExpressShipment(
                input.ShipmentId,
                input.SenderName,
                input.ReceiverName,
                input.Source,
                input.Destination,
                input.Weight,
                distance,
                state,
                priority,
                hours
            );

            DisplayBill(
                shipment.CalculateDeliveryCharge(),
                0m,
                0m
            );

            shipments[shipmentCount++] = shipment;
            SaveTracking(shipment);

            Console.WriteLine("\nExpress shipment booked successfully!");
            shipment.DisplayShipmentDetails();
        }

        static void DisplayAllShipments()
        {
            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < shipmentCount; i++)
            {
                Console.WriteLine("\n----- SHIPMENT DETAILS -----");
                shipments[i].DisplayShipmentDetails();

                Console.WriteLine(
                    $"Delivery Charge: Rs.{shipments[i].CalculateDeliveryCharge()}");
            }
        }

        static Shipment FindShipment(string id)
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null &&
                    shipment.ShipmentId.Equals(
                        id,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return shipment;
                }
            }

            throw new ShipmentNotFoundException(
                "Shipment not found. Please enter a valid shipment ID.");
        }

        static void TrackShipment()
        {
            string id = ReadString("Enter Shipment ID: ");
            Shipment shipment = FindShipment(id);

            if (shipment is ITrackable trackable)
            {
                trackable.TrackShipment();
                Console.WriteLine(
                    "Current Location: " + trackable.GetCurrentLocation());
            }
            else
            {
                Console.WriteLine(
                    "Tracking interface is not available for this shipment type.");
            }

            foreach (TrackingDetails? details in trackingDetails)
            {
                if (details != null &&
                    details.TrackingId.Equals(
                        "TRK" + shipment.ShipmentId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(details);
                }
            }
        }

        static void CalculateDeliveryCharges()
        {
            Console.WriteLine("\n1. Weight only");
            Console.WriteLine("2. Weight and Distance");
            Console.WriteLine("3. Weight, Distance and Insurance");

            int choice = ReadInt("Select option: ");

            double weight = ReadDouble("Enter Weight: ");
            decimal charge;

            switch (choice)
            {
                case 1:
                    charge = shipmentService.CalculateCharge(weight);
                    break;

                case 2:
                    double distance = ReadDouble("Enter Distance: ");
                    charge = shipmentService.CalculateCharge(weight, distance);
                    break;

                case 3:
                    double dist = ReadDouble("Enter Distance: ");
                    decimal insurance = ReadDecimal("Enter Insurance: ");

                    charge = shipmentService.CalculateCharge(
                        weight,
                        dist,
                        insurance
                    );
                    break;

                default:
                    Console.WriteLine("Invalid option!");
                    return;
            }

            Console.WriteLine($"Calculated Charge: Rs.{charge}");
        }

        static void CalculatePackageDimensions()
        {
            double length = ReadDouble("Enter Length (cm): ");
            double width = ReadDouble("Enter Width (cm): ");
            double height = ReadDouble("Enter Height (cm): ");

            PackageDimensions dimensions =
                new PackageDimensions(length, width, height);

            dimensions.DisplayDimensions();

            Console.WriteLine($"Volume: {dimensions.CalculateVolume()} cm³");
            Console.WriteLine(
                $"Volumetric Weight: {dimensions.CalculateVolumetricWeight()} kg");

            // Demonstrating struct value-copy behavior.
            PackageDimensions copiedDimensions = dimensions;

            copiedDimensions = new PackageDimensions(100, width, height);

            Console.WriteLine(
                $"\nOriginal Length: {dimensions.Length}");

            Console.WriteLine(
                $"Copied Length: {copiedDimensions.Length}");
        }

        static void UpdateShipmentStatus()
        {
            string id = ReadString("Enter Shipment ID: ");
            Shipment shipment = FindShipment(id);

            Console.WriteLine("1. Booked");
            Console.WriteLine("2. In Transit");
            Console.WriteLine("3. Out for Delivery");
            Console.WriteLine("4. Delivered");

            int choice = ReadInt("Select Status: ");

            string status = choice switch
            {
                1 => "Booked",
                2 => "In Transit",
                3 => "Out for Delivery",
                4 => "Delivered",
                _ => ""
            };

            if (status == "")
            {
                Console.WriteLine("Invalid status choice.");
                return;
            }

            shipment.UpdateDeliveryStatus(status);
            SaveTracking(shipment);

            Console.WriteLine("Delivery status updated successfully!");
        }

        static void CancelShipment()
        {
            string id = ReadString("Enter Shipment ID: ");
            Shipment shipment = FindShipment(id);

            if (shipment.DeliveryStatus == "Delivered")
            {
                Console.WriteLine("Delivered shipment cannot be cancelled.");
                return;
            }

            shipment.UpdateDeliveryStatus("Cancelled");
            SaveTracking(shipment);

            Console.WriteLine("Shipment cancelled successfully!");
        }

        static (int Total, int Delivered, int Pending, int Cancelled)
            GetShipmentStatistics()
        {
            int total = 0;
            int delivered = 0;
            int pending = 0;
            int cancelled = 0;

            foreach (Shipment? shipment in shipments)
            {
                if (shipment == null)
                    continue;

                total++;

                switch (shipment.DeliveryStatus)
                {
                    case "Delivered":
                        delivered++;
                        break;

                    case "Cancelled":
                        cancelled++;
                        break;

                    default:
                        pending++;
                        break;
                }
            }

            return (total, delivered, pending, cancelled);
        }

        static void DisplayShipmentStatistics()
        {
            var statistics = GetShipmentStatistics();

            Console.WriteLine("\n===== SHIPMENT STATISTICS =====");
            Console.WriteLine($"Total Shipments: {statistics.Total}");
            Console.WriteLine($"Delivered: {statistics.Delivered}");
            Console.WriteLine($"Pending: {statistics.Pending}");
            Console.WriteLine($"Cancelled: {statistics.Cancelled}");

            var (total, delivered, pending, cancelled) = statistics;

            Console.WriteLine("\nTuple Deconstruction:");
            Console.WriteLine(
                $"Total={total}, Delivered={delivered}, " +
                $"Pending={pending}, Cancelled={cancelled}");
        }
    }
}
