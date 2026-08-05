using OOP02.Class;
using OOP02.Struct;

namespace OOP02
{
    internal class Program
    {
        static void Main()
        {
            //OOP 02 – Smart Delivery Management System

            //Part 01 : Theoretical Questions

            #region Question01
            // a) What is the difference between a class and a struct? 
            // A class is a reference type, it is stored on the heap and accessed through a reference, Classes can have inheritance and polymorphism and have destructors
            // A struct is a value type, it is stored on the stack and accessed directly. structs do not have inheritance or polymorphism and destructors

            // b) Why are classes more suitable than structs for large applications? 
            // because they support inheritance and polymorphism, which allows for code reuse and flexibility. They also allow for encapsulation of data and behavior, making it easier to manage complex systems. Additionally, classes can be used to create objects that can be shared across different parts of the application, while structs are typically used for small, lightweight data structures.
            #endregion

            #region Question02
            // a) Which class is the parent class? 
            // Shipment

            // b) Which class is the child class?
            // ExpressShipment

            // c) What members are inherited by ExpressShipment? 
            // TrackingCode

            // d) Why is inheritance better than duplicating the same code in multiple classes? 
            // Inheritance allows for code reuse and reduces redundancy, making the codebase easier to maintain and update. It also promotes a hierarchical structure, which can improve organization and clarity in the code. Duplicating code can lead to inconsistencies and bugs, as changes made in one place may not be reflected in others.
            #endregion

            #region 
            DeliveryCenter center = new DeliveryCenter();
            Console.Write("Enter Delivery Center Name:\n");
            center.CenterName = Console.ReadLine();
            Console.WriteLine();

            DeliveryAddress defaultAddress = new DeliveryAddress("Cairo", "Tahrir", 1);

            // 3. Standard Shipment
            StandardShipment sh1 = new StandardShipment("SH001", "Laptop", 3, 80m, defaultAddress);

            // 4. Express Shipment
            ExpressShipment sh2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60m, defaultAddress, 30m);

            // 5. International Shipment
            InternationalShipment sh3 = new InternationalShipment("SH003", "Television", 8, 120m, defaultAddress, "Germany", 100m);

            // 7. Add shipments to center
            center.AddShipment(sh1);
            center.AddShipment(sh2);
            center.AddShipment(sh3);

            // 8. Print all shipments
            center.PrintAllShipments();

            // 9. Search for a shipment
            Console.WriteLine("Searching for SH002...");
            Shipment foundShipment = center["SH002"];
            if (foundShipment != null)
            {
                Console.WriteLine($"Found: {foundShipment.Description}");
            }

            // 10. Remove a shipment
            Console.WriteLine("\nRemoving SH001...");
            bool isRemoved = center.RemoveShipment("SH001");
            Console.WriteLine(isRemoved ? "Removed Successfully." : "Not Found.");

            // 11. Print remaining shipments
            center.PrintAllShipments();

            #endregion
        }
    }
}
