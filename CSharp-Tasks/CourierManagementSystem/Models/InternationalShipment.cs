
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class InternationalShipment : Shipment,
        ITrackable, IInsurable, IDeliverable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsCharge { get; set; }
        public decimal InternationalShippingCharge { get; set; }

        public InternationalShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            string destinationCountry,
            decimal customsCharge,
            decimal internationalShippingCharge)
            : base(shipmentId, senderName, receiverName,
                   source, destination, weight)
        {
            DestinationCountry = destinationCountry;
            CustomsCharge = customsCharge;
            InternationalShippingCharge = internationalShippingCharge;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return ((decimal)Weight * 500m)
                   
                   + InternationalShippingCharge;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine("Shipment Type: International");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Charge: Rs.{CustomsCharge}");
            Console.WriteLine($"International Shipping Charge: Rs.{InternationalShippingCharge}");
        }

        public void TrackShipment()
        {
            Console.WriteLine($"Tracking International Shipment: {ShipmentId}");
        }

        public string GetCurrentLocation()
        {
            return Destination;
        }

        public decimal CalculateInsurance()
        {
            // Illustrative insurance calculation
            return (decimal)Weight * 20m;
        }

        public void DisplayInsuranceDetails()
        {
            Console.WriteLine($"Insurance Charge: Rs.{CalculateInsurance()}");
        }

        public void DeliverShipment()
        {
            UpdateDeliveryStatus("Delivered");
            Console.WriteLine("International shipment delivered!");
        }

        public void UpdateDeliveryStatus()
        {
            base.UpdateDeliveryStatus("In Transit");
        }
    }
}
