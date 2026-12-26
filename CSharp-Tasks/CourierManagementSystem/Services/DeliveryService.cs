
using CourierManagement.Interfaces;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        public void DeliverShipment(IDeliverable shipment)
        {
            if (shipment == null)
            {
                throw new ArgumentNullException(nameof(shipment));
            }

            // DeliverShipment() itself updates the status to Delivered.
            shipment.DeliverShipment();

            Console.WriteLine("Shipment delivered successfully!");
        }
    }
}
