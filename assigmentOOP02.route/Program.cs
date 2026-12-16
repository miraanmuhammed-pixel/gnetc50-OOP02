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
    }
}