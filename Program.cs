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


        }
    }
}
