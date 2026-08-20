using System;

namespace ConsoleApp
{
    public class DeliveryCenter
    {
        private string centerName = string.Empty;
        private Shipment[] shipments;
        private int count;

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
                else
                    centerName = "Default Center";
            }
        }

        public Driver? CenterDriver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                return false;
            }

            if (count >= 20)
            {
                Console.WriteLine("Delivery center is full.");
                return false;
            }

            shipments[count] = shipment;
            count++;
            Console.WriteLine("Shipment Added Successfully.");
            return true;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }
                return null;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            int foundIndex = -1;
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                return false;
            }

            for (int i = foundIndex; i < count - 1; i++)
            {
                shipments[i] = shipments[i + 1];
            }

            shipments[count - 1] = null!;
            count--;
            Console.WriteLine("Shipment Removed Successfully.");
            return true;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("Delivery Center : " + CenterName);
            if (CenterDriver != null)
            {
                Console.WriteLine("Driver : " + CenterDriver.FullName);
            }
            Console.WriteLine("==============================================");

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
                if (i < count - 1)
                {
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------");
                    Console.WriteLine();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < count; i++)
            {
                ITrackable trackable = shipments[i];
                Console.WriteLine(trackable.GetTrackingStatus());
                Console.WriteLine();
            }
        }
    }
}
