using System;

namespace ConsoleApp
{
    public sealed class CompletedShipment : Shipment
    {
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public CompletedShipment(string trackingCode, string description, decimal weight, DeliveryAddress destination)
            : base(trackingCode, description, weight, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code  : " + TrackingCode);
            Console.WriteLine("Description    : " + Description);
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }

        public override string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Completed.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
