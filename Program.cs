using System;

namespace ConsoleApp
{
    /*
    // Part 01 — Theoretical Questions

    // Q1 Overloading, Overriding, and Binding
    a) What is the difference between Method Overloading and Method Overriding?
    - Method Overloading: Creating multiple methods in the same class with the same name but different parameter lists (signatures). It is resolved at compile time (Static Polymorphism / Early Binding).
    - Method Overriding: Redefining a base class method abstract in a derived class using the override keyword. It is resolved at runtime (Dynamic Polymorphism / Late Binding).

    b) What is the difference between Static Binding and Dynamic Binding?
    - Static Binding (Early Binding): The method call is bonded/linked to its implementation at compile-time based on the reference type.
    - Dynamic Binding (Late Binding): The method call is bonded/resolved at runtime based on the actual object type created in memory.

    // Q2 Sealed Classes and Methods
    a) What is the purpose of the sealed keyword when applied to a class?
    - Prevents other classes from inheriting from it.

    b) What is the difference between a sealed class and a sealed method?
    - A sealed class cannot be inherited at all.
    - A sealed method cannot be overridden any further in subsequent derived classes, but the class containing it can still be inherited.

    c) Can a sealed method be overridden? Why?
    - No, because the 'sealed' keyword explicitly forbids derived classes from overriding that specific method.
    */

    internal class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Driver
            Driver driver = new Driver(101, "Eslam Salim", "01097885976");

            // b. Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Ismailia Center");

            // c. Assign the Driver to the DeliveryCenter
            center.CenterDriver = driver;

            Console.WriteLine();

            // d. Create one StandardShipment
            DeliveryAddress address1 = new DeliveryAddress("123 Street", "ismailia", "11511");
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address1);

            // e. Create one ExpressShipment
            DeliveryAddress address2 = new DeliveryAddress("456 Street", "Giza", "12511");
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address2, 30);

            // f. Create one InternationalShipment
            DeliveryAddress address3 = new DeliveryAddress("789 Street", "Alexandria", "21511");
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, address3, "Germany", 100);

            // g. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine();

            // h. Print all shipments using PrintAllShipments()
            center.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            // j. Demonstrate both versions of UpdateWeight()
            Console.WriteLine("Original Weight: " + standard.Weight + " KG");
            standard.UpdateWeight(5);
            Console.WriteLine("Updated Weight: " + standard.Weight + " KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine("Updated Weight After Packing: " + standard.Weight + " KG");

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            // k. Build a Shipment[] holding mixed types and print all of them in a loop
            DeliveryAddress address4 = new DeliveryAddress("101 Canal St", "Port Said", "42511");
            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH004", "Medical Devices", 4, 150, address4, "UK", 120);

            DeliveryAddress address5 = new DeliveryAddress("202 Nile St", "Aswan", "81511");
            CompletedShipment completed = new CompletedShipment("SH005", "Books", 6, 50, address5);

            Shipment[] mixedShipments = new Shipment[]
            {
                standard,
                express,
                international,
                priority,
                completed
            };

            for (int i = 0; i < mixedShipments.Length; i++)
            {
                mixedShipments[i].PrintShipment();
                if (i < mixedShipments.Length - 1)
                {
                    Console.WriteLine();
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine();
                }
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Demonstrating Sealed Features...");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            // l. Demonstrate sealed class and sealed method
            // CompletedShipment is a sealed class: cannot be inherited
            Console.WriteLine("CompletedShipment is sealed (cannot be inherited).");

            // PriorityInternationalShipment has sealed override GenerateCustomsReport():
            Console.WriteLine("Calling sealed GenerateCustomsReport() from PriorityInternationalShipment:");
            priority.GenerateCustomsReport();
        }
    }
}
