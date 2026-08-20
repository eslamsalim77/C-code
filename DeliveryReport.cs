using System;

namespace ConsoleApp
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine("Insurance Cost: " + shipment.CalculateInsurance().ToString("0.00") + " EGP");
            }
        }
    }
}
