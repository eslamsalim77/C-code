using System;

namespace ConsoleApp
{
    /*
    // Part 01 — Theoretical Questions

    // Q1 Abstraction
    a) What is Abstraction in Object-Oriented Programming?
    - Abstraction is the concept of hiding complex internal implementation details and showing only essential features to the user.

    b) Why is abstraction considered one of the four pillars of OOP?
    - It reduces complexity, hides unnecessary details, increases code reusability, and makes software easier to maintain and extend.

    // Q2 Abstract Classes vs. Interfaces
    a) What is the difference between an Abstract Class and an Interface?
    - Abstract Class: Can contain both implemented methods and abstract methods, fields, constructors, and access modifiers. It supports single inheritance.
    - Interface: Defines a contract of what a class should do (method/property signatures without implementation). It cannot contain constructors or fields, and supports multiple implementation.

    b) When would you choose an Interface instead of an Abstract Class?
    - Choose an Interface when you want to define a contract for unrelated classes or when a class needs to implement multiple behaviors (multiple inheritance).

    c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
    - A class cannot inherit from multiple abstract classes (C# does not support multiple class inheritance).
    - Yes, a class can implement multiple interfaces.
    */

    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            // a. Create one StandardShipment
            DeliveryAddress address1 = new DeliveryAddress("123 Street", "Cairo", "11511");
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address1);

            // b. Create one ExpressShipment
            DeliveryAddress address2 = new DeliveryAddress("456 Street", "Giza", "12511");
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address2, 30);

            // c. Create one InternationalShipment
            DeliveryAddress address3 = new DeliveryAddress("789 Street", "Alexandria", "21511");
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, address3, "Germany", 100);

            // d. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine();

            // e. Print all shipment details
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            standard.PrintShipment();
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            express.PrintShipment();
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            international.PrintShipment();
            Console.WriteLine();

            // f. Print the tracking status of every shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            center.PrintTrackingStatuses();

            // g. Print the insurance cost of every shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine("Standard Shipment Insurance  : " + standard.CalculateInsurance().ToString("0.00") + " EGP");
            Console.WriteLine();
            Console.WriteLine("Express Shipment Insurance   : " + express.CalculateInsurance().ToString("0.00") + " EGP");
            Console.WriteLine();
            Console.WriteLine("International Shipment Insurance : " + international.CalculateInsurance().ToString("0.00") + " EGP");
            Console.WriteLine();

            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using ITrackable[]...");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            ITrackable[] trackables = new ITrackable[]
            {
                standard,
                express,
                international
            };

            for (int i = 0; i < trackables.Length; i++)
            {
                Console.WriteLine(trackables[i].GetTrackingStatus());
                Console.WriteLine();
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using IInsurable[]...");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            IInsurable[] insurables = new IInsurable[]
            {
                standard,
                express,
                international
            };

            for (int i = 0; i < insurables.Length; i++)
            {
                Console.WriteLine("Insurance Cost : " + insurables[i].CalculateInsurance().ToString("0.00") + " EGP");
                Console.WriteLine();
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine("==========================================");
        }
    }
}
