namespace Assignment_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 Object Copying
            //a) What happens when you assign one object variable to another object variable?
            //the reference will copy the value and save in heap both variables will point to the same object in memoryboth variables will point to the same object in memory
            //b) Does assigning one object to another create a new object? Explain.
            //No, it does not create a new object. It simply copies the reference of the existing object to the new variable. Both variables will refer to the same object in memory.
            //c) What is the difference between shallow copy and deep copy?
            //A shallow copy creates a new object but does not create copies of the objects that are referenced by the original object. Instead, it copies the references to those objects.
            #endregion
            #region Question02 Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy?
            //A shallow copy creates a new object but does not create copies of the objects that are referenced by the original object. Instead, it copies the references to those objects.
            //b) What is a Deep Copy?
            //A deep copy creates a new object and also creates copies of all the objects that are referenced by the original object. This means that the new object is completely independent of the original object and any changes made to one object will not affect the other.
            //c) What happens to reference-type members when a Shallow Copy is created?
            //When a shallow copy is created, the reference-type members of the original object are not copied. Instead, the references to those members are copied to the new object. This means that both the original and the new object will refer to the same instances of the reference-type members. Any changes made to those members through one object will be reflected in the other object as well.
            //d) What happens to reference-type members when a Deep Copy is created?
            //When a deep copy is created, the reference-type members of the original object are also copied to the new object. This means that the new object will have its own copies of the reference-type members, and any changes made to those members through one object will not affect the other object.
            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //One situation where deep copy would be safer than shallow copy is when you have an object that contains mutable reference-type members, and you want to create a new object that is completely independent of the original object. In this case, using a deep copy ensures that any changes made to the reference-type members of the new object will not affect the original object, and vice versa. This can help prevent unintended side effects and make your code more robust.

            #endregion
            #region Quesation03 Static Members
            //a) What is a static field, and how is it different from an instance field?
            //A static field is a variable that is shared among all instances of a class, while an instance field is a variable that belongs to a specific instance of a class. Static fields are declared using the static keyword and can be accessed without creating an instance of the class, while instance fields require an instance of the class to be accessed.
            //b) What is a static method? Can a static method directly access instance members?
            //A static method is a method that belongs to the class itself rather than to any specific instance of the class. It can be called without creating an instance of the class. A static method cannot directly access instance members (fields or methods) because it does not have a reference to any specific instance of the class. To access instance members, a static method would need to create an instance of the class or receive an instance as a parameter.
            //c) What is a static constructor, and when is it executed?
            //A static constructor is a special constructor that is used to initialize static members of a class. It is executed automatically by the runtime before any static members are accessed or any instances of the class are created. A static constructor does not take any parameters and cannot be called directly. It is executed only once, regardless of how many instances of the class are created.
            //d) What is a static class? Can you create an object from a static class?
            //A static class is a class that cannot be instantiated and can only contain static members (fields, methods, properties, etc.). You cannot create an object from a static class because it is not meant to represent an instance of an object. Instead, it serves as a container for related static members that can be accessed directly through the class itself.

            #endregion
            #region Question04 Extension Methods
            //a) What is an Extension Method?
            //A static method that adds behavior to an existing type without modifying or inheriting from it. It is called like an instance method.
            //b) What keyword must be used in the first parameter of an extension method?
            //The first parameter of an extension method must use the "this" keyword, followed by the type that the method is extending.
            //c) Where must an extension method be declared?
            //An extension method must be declared in a static class. The static class can be in any namespace, but it must be accessible to the code that wants to use the extension method.
            //d) Can an extension method access private members of the class it extends?
            //No, an extension method cannot access private members of the class it extends. Extension methods can only access public and protected members of the class they are extending. They do not have special access privileges to the private members of the class.

            #endregion
            #region Question05 Partial Classes and Partial Methods
            //a) What is a Partial Class?
            //A partial class allows the definition of a class to be split across multiple files. This is useful when working with large classes or when different developers are working on different parts of the same class.
            //b) Why would a developer split one class into multiple files?
            //A developer might split a class into multiple files to improve code organization, maintainability, and collaboration. It allows different developers to work on different parts of the class without causing merge conflicts. It also helps in managing large classes by breaking them down into smaller, more manageable pieces.
            //c) What is a Partial Method?
            //A partial method is a method that is declared in one part of a partial class and can be implemented in another part of the same partial class. If the method is not implemented, the compiler removes the method declaration and any calls to it, resulting in no performance overhead.
            //d) What happens if a declared partial method has no implementation?
            //If a declared partial method has no implementation, the compiler will remove the method declaration and any calls to it during compilation. This means that there will be no performance overhead, and the method will effectively not exist in the compiled code.

            #endregion

            #region Question06
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");

            // First use of Shipment triggers the static constructor
            Shipment s1 = new StandardShipment("SH001", 3, new DeliveryAddress("Cairo", "Tahrir St"), "In Transit");

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine("Standard Shipment Created");
            Shipment s2 = new ExpressShipment("SH002", 2, new DeliveryAddress("Alexandria", "Corniche"), "Out For Delivery");
            Console.WriteLine("Express Shipment Created");
            Shipment s3 = new InternationalShipment("SH003", 8, new DeliveryAddress("Riyadh", "Olaya St"), "Delivered");
            Console.WriteLine("International Shipment Created");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // Reference assignment
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Shipment assigned = s1;
            Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assigned.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(s1, assigned)}");
            Shipment realCopy = s1.CopyShipment();
            Console.WriteLine($"Real Copy Same Object : {ReferenceEquals(s1, realCopy)}");

            // Shallow copy
            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');
            Shipment shallow = s1.ShallowCopy();
            PrintAddresses(s1, shallow);
            Console.WriteLine("Changing copied shipment address...");
            shallow.DeliveryAddress.City = "Giza";
            PrintAddresses(s1, shallow);
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.DeliveryAddress, shallow.DeliveryAddress)}");
            s1.DeliveryAddress.City = "Cairo"; // reset for the next demo

            // Deep copy
            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');
            Shipment deep = s1.DeepCopy();
            PrintAddresses(s1, deep);
            Console.WriteLine("Changing copied shipment address...");
            deep.DeliveryAddress.City = "Giza";
            PrintAddresses(s1, deep);
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.DeliveryAddress, deep.DeliveryAddress)}");

            // Extension methods
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {s1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {s3.IsDelivered()}");

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            s1.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            s1.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }

        static void PrintAddresses(Shipment original, Shipment copy)
        {
            Console.WriteLine($"Original Shipment Address : {original.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {copy.DeliveryAddress.City}");
        }
    }

            #endregion

}
    
