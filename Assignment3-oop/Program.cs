namespace Assignment3_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Q1 Overloading, Overriding, and Binding
            //a) What is the difference between Method Overloading and Method Overriding?
            /*Method Overloading: is a feature that allows a class to have multiple methods with the same name
            but different parameters (different type, number, or order of parameters). It is resolved at compile time (static binding).
            Method Overriding: is a feature that allows a derived class to provide a specific implementation of a method
            that is already defined in its base class. It is resolved at runtime (dynamic binding).*/
            //b) What is the difference between Static Binding and Dynamic Binding?
            /*Static Binding: is the process of resolving method calls at compile time. It is used with method overloading and non-virtual methods.
            Dynamic Binding: is the process of resolving method calls at runtime. It is used for method overriding and polymorphism.*/
            #endregion
            #region Q2 Sealed Classes and Methods
            //a) What is the purpose of the sealed keyword when applied to a class?
            /*The sealed keyword is used to prevent a class from being inherited by other classes. 
             It can also be used to prevent a method from being overridden in a derived class.*/
            //b) What is the difference between a sealed class and a sealed method?
            //A sealed class is a class that cannot be inherited by other classes. A sealed method is a method that cannot be overridden in a derived class.
            //c) Can a sealed method be overridden? Why?
            //No, a sealed method cannot be overridden because it is marked as final and cannot be changed in any derived class.
            #endregion
            #endregion
            #region Part 02 — Practical
            //a. Create a Driver.
            Console.WriteLine("Enter Driver Data:");
            Console.Write("Driver ID: ");
            int driverId = int.Parse(Console.ReadLine()!);
            Console.Write("Full Name: ");
            string fullName = Console.ReadLine()!;
            Console.Write("Phone Number: ");
            string phoneNumber = Console.ReadLine()!;
            Driver driver = new Driver(driverId, fullName, phoneNumber);
            // b. Create a DeliveryCenter.
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine()!;
            DeliveryCenter center = new DeliveryCenter();
            center!.CenterName = centerName;
            //c.Assign the Driver to the DeliveryCenter.
            center.Driver = driver;
            //d.Create one StandardShipment.
            StandardShipment standardShipment = ReadStandardShipment();
            center.AddShipment(standardShipment);
            //e.Create one ExpressShipment.
            ExpressShipment expressShipment = ReadExpressShipment();
            center.AddShipment(expressShipment);
            //f.Create one InternationalShipment.
            InternationalShipment internationalShipment = ReadInternationalShipment();
            center.AddShipment(internationalShipment);
            // h. Print all shipments
            center.PrintAllShipments();


            // i. Call DeliveryHelper.PrintShipmentDetails()
            Console.WriteLine("\nPrinting Using DeliveryHelper...\n");

            DeliveryHelper.PrintShipmentDetails(standardShipment);

            Console.WriteLine("\n");

            DeliveryHelper.PrintShipmentDetails(expressShipment);

            Console.WriteLine("\n");

            DeliveryHelper.PrintShipmentDetails(internationalShipment);


            // j. Demonstrate both versions of UpdateWeight()
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Updating Weight...\n");

            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");

            // First version
            standardShipment.UpdateWeight(5);

            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG");

            // Second version
            standardShipment.UpdateWeight(5, 0.5);

            Console.WriteLine(
                $"Updated Weight After Packing : {standardShipment.Weight} KG"
            );


            // k. Build a Shipment[] holding mixed types
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Printing Using Shipment[]...\n");

            Shipment[] shipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }


            // l. Demonstrate Sealed Class and Sealed Method

            // Sealed Class
            CompletedShipment completed = new CompletedShipment(
               "SH004",
                "Keyboard",
                1,
                50,
                null
            );

            // This object can be created successfully.
            completed.PrintShipment();

            // But no class can inherit from CompletedShipment.

            // Sealed Method
            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "SH005",
                    "Camera",
                    2,
                    100,
                    null,
                    "France",
                    50
                );
            priority.GenerateCustomsReport();
            // Further derived classes cannot override GenerateCustomsReport() because it is sealed.
        }
            #endregion
        static StandardShipment ReadStandardShipment()
        {
            Console.WriteLine("\nEnter Standard Shipment Data:");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine()!;

            Console.Write("Description: ");
            string description = Console.ReadLine()!;

            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

            return new StandardShipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                null
            );
        }
        static ExpressShipment ReadExpressShipment()
        {
            Console.WriteLine("\nEnter Express Shipment Data:");
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine()!;
            Console.Write("Description: ");
            string description = Console.ReadLine()!;
            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine()!);
            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine()!);
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine()!);
            return new ExpressShipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                null,
                extraFee
            );
        }
        static InternationalShipment ReadInternationalShipment()
        {
            Console.WriteLine("\nEnter International Shipment Data:");
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine()!;
            Console.Write("Description: ");
            string description = Console.ReadLine()!;
            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine()!);
            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine()!);
            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine()!;
            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);
            return new InternationalShipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                null,
                destinationCountry,
                customsFee
            );
        }
    }
}
