namespace CourierManagement.Services
{
    public class ShipmentService
    {
        // Early Binding - Method Overloading

        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50m;
        }

        public decimal CalculateCharge(double weight, double distance)
        {
            return ((decimal)weight * 50m) + ((decimal)distance * 2m);
        }

        public decimal CalculateCharge(
            double weight,
            double distance,
            decimal insuranceCharge)
        {
            return ((decimal)weight * 50m)
                   + ((decimal)distance * 2m)
                   + insuranceCharge;
        }
    }
}