using System;

namespace ConsoleApp
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    extraFee = 0;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code  : " + TrackingCode);
            Console.WriteLine("Extra Fee      : " + ExtraFee + " EGP");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }

        public override string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Out for Delivery.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
