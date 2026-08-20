using System;

namespace ConsoleApp
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report (Sealed) for " + TrackingCode + " to " + DestinationCountry);
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Priority International Shipment");
            Console.WriteLine();
            base.PrintShipment();
        }
    }
}
