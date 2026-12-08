namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#region Part 01 — Theoretical Questions
            //#region Q1
            //Console.WriteLine("------Q1------");
            //Console.WriteLine("------a------");
            //Console.WriteLine("method overloading is many methods with the same name but different parameters/n" +
            //    "method overriding is same method but different implementation");
            //Console.WriteLine("------b------");
            //Console.WriteLine("static binding is resolved at compile time and not use virtual keyword /n" +
            //    "dynamic binding is resolved at runtime and use virtual keyword");
            //#endregion
            //#region Q2
            //Console.WriteLine("------Q2------");
            //Console.WriteLine("------a------");
            //Console.WriteLine("the purpose of sealed keyword is to prevent class to be inherited");
            //Console.WriteLine("------b------");
            //Console.WriteLine("sealed class to prevent inheritance but sealed methods to prevent further overriding");
            //Console.WriteLine("------c------");
            //Console.WriteLine("no can't override because the method is sealed");

            //#endregion
            // #endregion

            #region Part 02 — Practical
            // 1. Create Driver

            Driver driver = new Driver
            {
                driverId = 1,
                fullName = "John Doe",
                phoneNumber = "123-456-7890"
            };
            // 2. Create DeliveryCenter and Assign Driver

            // 3. Create Delivery Address

            DeliveryCenter deliveryCenter = new DeliveryCenter
            {
                CenterName = "Main Delivery Center",
                driver = driver
            };
            // 4. Create Shipments

            DeliveryAddress address = new DeliveryAddress("123 Main St", "Cityville", 123);
            StandardShipment standardShipment = new StandardShipment("STD123", "Standard Package", 2.5, 10.00m, address);
            ExpressShipment expressShipment = new ExpressShipment("EXP456", "Express Package", 1.0, 25.00m,address,60.0m);
            InternationalShipment internationalShipment = new InternationalShipment("INT789", "International Package", 3.0, 50.00m, address, "Canada", 15.00m);
            // 5. Add Shipments to DeliveryCenter

            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            // 6. Print All Shipments

            deliveryCenter.PrintAllShipments();

            // 7. Print Using DeliveryHelper

            Console.WriteLine("------------------PrintShipmentDetails(standardShipment)------------------");
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("------------------PrintShipmentDetails(expressShipment)------------------");
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("------------------PrintShipmentDetails(internationalShipment)------------------");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine("------------------------------------");

            // 8. Demonstrate Method Overloading
            //    UpdateWeight()

            Console.WriteLine($"Original Weight: {standardShipment.weight} KG");

            standardShipment.updateweight(5);

            Console.WriteLine($"Updated Weight: {standardShipment.weight} KG");

            standardShipment.updateweight(5, 0.5);

            Console.WriteLine($"Updated Weight After Packing: {standardShipment.weight} KG");

            // 9. Demonstrate Polymorphism Using Shipment[]

            Shipment[] shipments =
{
      standardShipment,
    expressShipment,
    internationalShipment
};
            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine(shipment.PrintShipment());
                Console.WriteLine("-----------------------------");
            }
            // 10. Demonstrate Sealed Class


            CompletedShipment completedShipment = new CompletedShipment("CMP001", "Completed Package", 2.0, 15.00m, address);
            // can't inherit from CompletedShipment because it is sealed

            PriorityInternationalShipment priorityInternationalShipment = new PriorityInternationalShipment("PRI001", "Priority International Package", 4.0, 75.00m, address, "Germany", 20.00m);
            Console.WriteLine(priorityInternationalShipment.GenerateCustomsReport());
            #endregion
        }
    }
}
