namespace assigmentOOP02.route;

class Program
{
    static void Main(string[] args)
    {
        #region q1

        //a) What is the difference between a class and a struct?
        
        //Memory & Type: A class is a Reference Type stored on the Heap (with a reference on the Stack), while a struct is a Value Type stored directly on the Stack.
        // Copy Behavior: Assigning a class variable copies only the memory reference (both variables point to the same object), whereas assigning a struct copies the entire value (creating an independent copy).
        // Inheritance: Classes support inheritance (Child : Parent), while structs do not support inheritance.
        // Nullability: A class variable can be null by default, while a struct cannot be null unless explicitly made nullable (?).

       // b) Why are classes more suitable than structs for large applications?
       
       //OOP Features: Large applications rely heavily on Inheritance and Polymorphism to organize and reuse code, which are only supported by classes.
       // Shared State: Classes allow multiple parts of an application to reference and update the same object instance in memory.
       
        #endregion

        #region q2

        //a) Which class is the parent class? Shipment (Base class).
        //b) Which class is the child class? ExpressShipment (Derived class).
        //c) What members are inherited by ExpressShipment? All non-private members of Shipment, specifically the TrackingCode public property (note: constructors are not inherited).

        //d) Why is inheritance better than duplicating the same code in multiple classes?
        // Follows the DRY (Don't Repeat Yourself) principle, reducing code duplication.
        //Easier Maintenance: Fixing a bug or updating logic in the parent class automatically applies to all child classes.
        #endregion


        #region q3 


            // 1 & 2. Create DeliveryCenter and read center name
            // Console.Write("Enter Delivery Center Name: ");
            // string centerName = Console.ReadLine();
            // DeliveryCenter center = new DeliveryCenter(centerName);
            //
            // // 3. Create one StandardShipment
            // Console.WriteLine("\n--- Enter Standard Shipment Data ---");
            // Console.Write("Tracking Code: ");
            // string code1 = Console.ReadLine();
            //
            // Console.Write("Description: ");
            // string desc1 = Console.ReadLine();
            //
            // Console.Write("Weight: ");
            // decimal.TryParse(Console.ReadLine(), out decimal weight1);
            //
            // Console.Write("Delivery Fee: ");
            // decimal.TryParse(Console.ReadLine(), out decimal fee1);
            //
            // Console.Write("City: ");
            // string city1 = Console.ReadLine();
            //
            // Console.Write("Street: ");
            // string street1 = Console.ReadLine();
            //
            // Console.Write("Building Number: ");
            // int.TryParse(Console.ReadLine(), out int building1);
            //
            // DeliveryAddress addr1 = new DeliveryAddress(city1, street1, building1);
            // StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, addr1);
            //
            // // 4. Create one ExpressShipment
            // Console.WriteLine("\n--- Enter Express Shipment Data ---");
            // Console.Write("Tracking Code: ");
            // string code2 = Console.ReadLine();
            //
            // Console.Write("Description: ");
            // string desc2 = Console.ReadLine();
            //
            // Console.Write("Weight: ");
            // decimal.TryParse(Console.ReadLine(), out decimal weight2);
            //
            // Console.Write("Delivery Fee: ");
            // decimal.TryParse(Console.ReadLine(), out decimal fee2);
            //
            // Console.Write("City: ");
            // string city2 = Console.ReadLine();
            //
            // Console.Write("Street: ");
            // string street2 = Console.ReadLine();
            //
            // Console.Write("Building Number: ");
            // int.TryParse(Console.ReadLine(), out int building2);
            //
            // Console.Write("Extra Fee: ");
            // decimal.TryParse(Console.ReadLine(), out decimal extraFee);
            //
            // DeliveryAddress addr2 = new DeliveryAddress(city2, street2, building2);
            // ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, addr2, extraFee);
            //
            // // 5. Create one InternationalShipment
            // Console.WriteLine("\n--- Enter International Shipment Data ---");
            // Console.Write("Tracking Code: ");
            // string code3 = Console.ReadLine();
            //
            // Console.Write("Description: ");
            // string desc3 = Console.ReadLine();
            //
            // Console.Write("Weight: ");
            // decimal.TryParse(Console.ReadLine(), out decimal weight3);
            //
            // Console.Write("Delivery Fee: ");
            // decimal.TryParse(Console.ReadLine(), out decimal fee3);
            //
            // Console.Write("City: ");
            // string city3 = Console.ReadLine();
            //
            // Console.Write("Street: ");
            // string street3 = Console.ReadLine();
            //
            // Console.Write("Building Number: ");
            // int.TryParse(Console.ReadLine(), out int building3);
            //
            // Console.Write("Destination Country: ");
            // string country = Console.ReadLine();
            //
            // Console.Write("Customs Fee: ");
            // decimal.TryParse(Console.ReadLine(), out decimal customsFee);
            //
            // DeliveryAddress addr3 = new DeliveryAddress(city3, street3, building3);
            // InternationalShipment international = new InternationalShipment(code3, desc3, weight3, fee3, addr3, country, customsFee);
            //
            // // 6. Add shipments to the delivery center
            // center.AddShipment(standard);
            // center.AddShipment(express);
            // center.AddShipment(international);
            //
            // // 7. Print all shipments
            // center.PrintAllShipments();
            //
            // // 8. Search for a shipment using tracking code indexer
            // Console.Write("\nEnter tracking code to search: ");
            // string searchCode = Console.ReadLine();
            // Shipment found = center[searchCode];
            // if (found != null)
            // {
            //     Console.WriteLine("\nShipment Found:");
            //     found.PrintShipment();
            // }
            // else
            // {
            //     Console.WriteLine("Shipment not found.");
            // }
            //
            // // 9. Remove one shipment using tracking code
            // Console.Write("\nEnter tracking code to remove: ");
            // string removeCode = Console.ReadLine();
            // if (center.RemoveShipment(removeCode))
            // {
            //     Console.WriteLine("Shipment removed successfully.");
            // }
            // else
            // {
            //     Console.WriteLine("Shipment not found, nothing removed.");
            // }
            //
            // // 10. Print remaining shipments
            // center.PrintAllShipments();
            
     
        #endregion

        #region q4 assihment3

        // // a. Create a Driver
        // Driver driver = new Driver(101, "Ahmed Mohamed", "01000000000");
        //
        // // b. Create a DeliveryCenter
        // DeliveryCenter center = new DeliveryCenter("Cairo Main Hub");
        //
        // // c. Assign the Driver to the DeliveryCenter
        // center.AssignedDriver = driver;
        //
        // // Addresses
        // DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Nasr City", 15);
        // DeliveryAddress addr2 = new DeliveryAddress("Giza", "Dokki", 8);
        // DeliveryAddress addr3 = new DeliveryAddress("Dubai", "Marina", 22);
        //
        // // d, e, f. Create Standard, Express, and International Shipments
        // StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3m, 80m, addr1);
        // ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2m, 100m, addr2, 50m);
        // InternationalShipment s3 = new InternationalShipment("SH003", "Documents", 1m, 150m, addr3, "UAE", 120m);
        //
        // // g. Add all shipments to the DeliveryCenter
        // center.AddShipment(s1);
        // center.AddShipment(s2);
        // center.AddShipment(s3);
        //
        // // h. Print all shipments using PrintAllShipments()
        // center.PrintAllShipments();
        //
        // // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment
        // Console.WriteLine("\n=== Using DeliveryHelper ===");
        // DeliveryHelper.PrintShipmentDetails(s1);
        // DeliveryHelper.PrintShipmentDetails(s2);
        // DeliveryHelper.PrintShipmentDetails(s3);
        //
        // // j. Demonstrate both versions of UpdateWeight()
        // s1.UpdateWeight(4m);
        // s2.UpdateWeight(2.5m, 0.5m);
        //
        // // k. Build a Shipment[] holding mixed types and print all of them in a loop
        // Console.WriteLine("\n=== Mixed Array Polymorphism Loop ===");
        // Shipment[] mixedShipments = { s1, s2, s3 };
        // foreach (Shipment s in mixedShipments)
        // {
        //     s.PrintShipment();
        //     Console.WriteLine("---------------------------------");
        // }
        //
        // // l. Demonstrate the sealed class and sealed method
        // CompletedShipment completed = new CompletedShipment("SH004", "Books", 5m, 60m, addr1, DateTime.Now);
        // completed.PrintShipment();
        // Console.WriteLine("---------------------------------");
        //
        // PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment("SH005", "Medical Kit", 2m, 200m, addr3, "Germany", 150m);
        // priorityIntl.GenerateCustomsReport();
        //
        //

        #endregion

        #region q5 assigment 4

        //
        //Q1 Abstraction

         //   a- What is Abstraction in Object-Oriented Programming?
            // Abstraction is the process of hiding complex implementation details and showing only the essential features and behavior of an object to the outside world (focusing on what an object does rather than how it does it).
           // b Why is abstraction considered one of the four pillars of OOP?
            // Because it reduces code complexity, enforces a clear contract/blueprint for derived classes, improves maintainability, and allows developers to work with high-level concepts without needing to know the internal logic of every class.


        DeliveryCenter center = new DeliveryCenter("Cairo Main Hub");
        center.AssignedDriver = new Driver(101, "Ahmed Mohamed", "01000000000");

        DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Nasr City", 15);
        DeliveryAddress addr2 = new DeliveryAddress("Giza", "Dokki", 8);
        DeliveryAddress addr3 = new DeliveryAddress("Dubai", "Marina", 22);

        // a, b, c. Create Standard, Express, and International Shipments
        StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3m, 80m, addr1);
        ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2m, 100m, addr2, 50m);
        InternationalShipment s3 = new InternationalShipment("SH003", "Documents", 1m, 150m, addr3, "UAE", 120m);

        // d. Add all shipments to the DeliveryCenter
        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        // e. Print all shipment details
        center.PrintAllShipments();

        // f. Print the tracking status of every shipment
        center.PrintTrackingStatuses();

        Console.WriteLine("\n=== DeliveryReport: Tracking & Insurance ===");
        DeliveryReport.PrintShipment(s1);
        DeliveryReport.PrintInsurance(s1);
        Console.WriteLine("---------------------------------");
        DeliveryReport.PrintShipment(s2);
        DeliveryReport.PrintInsurance(s2);
        Console.WriteLine("---------------------------------");
        DeliveryReport.PrintShipment(s3);
        DeliveryReport.PrintInsurance(s3);

        // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
        Console.WriteLine("\n=== ITrackable[] Array ===");
        ITrackable[] trackableItems = { s1, s2, s3 };
        foreach (ITrackable item in trackableItems)
        {
            Console.WriteLine(item.GetTrackingStatus());
        }

        // i. Store the shipment objects in an IInsurable[] array and print their insurance values
        Console.WriteLine("\n=== IInsurable[] Array ===");
        IInsurable[] insurableItems = { s1, s2, s3 };
        foreach (IInsurable item in insurableItems)
        {
            Console.WriteLine($"Insurance: {item.CalculateInsurance():F2} EGP");
        }
   
        #endregion

        #region assigment 5 q1

        //a) What happens when you assign one object variable to another object variable?
//Both variables point to the exact same object in the Heap memory. Only the
   //memory address (reference) is copied, not the object's actual data
   
   // b) Does assigning one object to another create a new object? Explain.
   //   No, it does not create a new object. No new memory is allocated on the Heap; it only creates another reference variable pointing to the existing object.
  
   //c) What is the difference between copying an object and copying its reference?
   // Copying a reference duplicates the memory address so two variables share one object, whereas copying an object allocates new memory on the Heap and creates a separate duplicate with the same values.
  
   
        #endregion

        #region q2

        // a) What is a Shallow Copy?
        //  A Shallow Copy creates a new object and copies all value-type fields bit-by-bit, but for reference-type fields, it only copies their memory addresses (references) rather than duplicating the nested objects.

        //b) What is a Deep Copy?
        // A Deep Copy creates a completely independent duplicate of the original object, including creating new copies of all nested reference-type objects inside it
        
        //c) What happens to reference-type members when a Shallow Copy is created?
        //  Both the original and the copied objects share the exact same nested reference-type objects. Changing a nested object through one copy will affect the other.
        
        // d) What happens to reference-type members when a Deep Copy is created?
        // New, independent instances of the nested reference-type objects are created for the copy, so modifying one will not affect the other
        
        // e) Give one situation where Deep Copy would be safer than Shallow Copy.
        // When cloning a Shipment that contains a DeliveryAddress object so a customer can modify the address for a new order; Deep Copy ensures the original shipment's address is not accidentally overwritten.
        
        
        #endregion

        #region q3 static members
        //a) What is a static field, and how is it different from an instance field?
        //  A static field belongs to the class itself and is shared among all instances (stored once in memory), whereas an instance field belongs
        // to a specific object and each object has its own separate copy.

        //b) What is a static method? Can a static method directly access instance members?
        // A static method belongs to the class and is called using the class name without creating an object. No, it cannot directly access instance members because it has no this reference pointing to a specific object.
        
        //c) What is a static constructor, and when is it executed?
        // A static constructor is used to initialize static fields or perform one-time setup for a class. It is executed automatically by the CLR only once, right before the first object is created or any static member is accessed.
        
        
        //d) What is a static class? Can you create an object from a static class?
        // A static class is a class that can only contain static members and cannot be inherited. No, you cannot instantiate (create an object from) a static class using the new keyword.

        #endregion

        #region q4 extension methods
    //      a) What is an Extension Method?
    //          An extension method allows you to add new methods to existing types (classes, structs, or interfaces) without modifying their source code, recompiling, or inheriting from them.
    //      
    //        b) What keyword must be used in the first parameter of an extension method?
    //         The this keyword must be used before the type of the first parameter.
    //
    //  c) Where must an extension method be declared?
    //      It must be declared as a static method inside a non-generic, top-level static class.
    //
    // d) Can an extension method access private members of the class it extends?
    //  No, because extension methods are external static methods, they can only access public (or accessible internal) members and cannot access private members.

        

        #endregion
    }
}