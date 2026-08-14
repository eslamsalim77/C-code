using System;

namespace ConsoleApp
{
    /*
    // Part1

    // q1
    a) What is the difference between a class and a struct?
    - A class is a reference type allocated on the heap
      supports inheritance and defaults to null
    - A struct is a value type allocated on the stack
      does not support inheritance and stores data directly.

    b) Why are classes more suitable than structs for large applications?
    - Classes support core OOP principles like inheritance and polymorphism.
    - Reference passing avoids expensive memory copying of large data structures.

    // q2
    a) Which class is the parent class?
    - base class

    b) Which class is the child class?
    - derived class

    c) What members are inherited by ExpressShipment?
    - ExpressShipment inherits the TrackingCode property (and any accessible members of Shipment).

    d) Why is inheritance better than duplicating the same code in multiple classes?
    - Inheritance eliminates code duplication, promotes reuse, simplifies maintenance, and enables polymorphism.
    */

    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter Delivery Center Name:");
            string centerName = Console.ReadLine() ?? "Cairo Center";
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine();

            DeliveryAddress address1 = new DeliveryAddress("123 Street", "Cairo", "11511");
            StandardShipment standard = new StandardShipment("Shipment1", "Laptop", 3, 80, address1);

            DeliveryAddress address2 = new DeliveryAddress("456 Street", "Giza", "12511");
            ExpressShipment express = new ExpressShipment("Shipment2", "Mobile Phone", 2, 60, address2, 30);

            DeliveryAddress address3 = new DeliveryAddress("789 Street", "Alexandria", "21511");
            InternationalShipment international = new InternationalShipment("Shipment3", "Television", 8, 120, address3, "Germany", 100);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine();

            center.PrintAllShipments();

            Console.WriteLine();

            Console.WriteLine("Enter Tracking Code to Remove:");
            Console.WriteLine("Shipment2");
            center.RemoveShipment("Shipment2");

            Console.WriteLine();

            Console.WriteLine("==============================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==============================================");

            for (int i = 0; center[i] != null; i++)
            {
                center[i]?.PrintShipment();
                if (center[i + 1] != null)
                {
                    Console.WriteLine("----------------------------------------------");
                }
            }
        }
    }
}
