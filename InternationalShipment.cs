using System;

namespace ConsoleApp
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry = string.Empty;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    destinationCountry = "Unknown Country";
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    customsFee = 0;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report for " + TrackingCode + " to " + DestinationCountry);
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code       : " + TrackingCode);
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
        }

        public override string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
