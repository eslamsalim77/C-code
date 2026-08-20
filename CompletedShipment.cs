using System;

namespace ConsoleApp
{
    public sealed class CompletedShipment : Shipment
    {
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
            base.PrintShipment();
        }
    }
}
