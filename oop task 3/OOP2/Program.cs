namespace OOP3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Questions
            // Q1 
            //A 
            // method overloading is one person - many tasks, same method different pram,
            // method overriding is many people - many tasks , same method different implamantion
            // B
            // static binding is you make a methode with new keyword, and if you try to choose method from parent in child obj he will get that some parent has not son
            // Dynamic is  you make the methods in parent with viratual keyWord , in son if you make it  as override and in the main you tried to choose obj from any son he will show it
            // 
            // Q2
            // A
            // you decide that class can not be inhrited 
            // B
            // sealed class is you can not be inhrited , but method is you can inhrit the class but you cannot inhrit this method
            // C
            // no you cant do any override because you make it as sealed 
            #endregion


            // 1.
            Driver driver = new Driver(1, "Bebo", "014414513");

            // 2. Create a DeliveryCenter

            DeliveryCenter center = new DeliveryCenter();

            center.Driver = driver;


            //
            DeliveryAddress standardAdress = new DeliveryAddress("Minia", "street 5", 61);
            DeliveryAddress expressAdress = new DeliveryAddress("Aswan", "street 23", 62);
            DeliveryAddress internationalAdress = new DeliveryAddress("Amreica", "street2", 56);
            

            // 3. Create StandardShipment


            StandardShipment standard = new StandardShipment("10", "cairo", 23, 50, standardAdress);

            // 4. 

            ExpressShipment express = new ExpressShipment(20.0m,"12-2m","gloves", 100,50,expressAdress);


            // 5. Create InternationalShipment
           

            InternationalShipment international = new InternationalShipment("america",100,"100 - f4","ball",500,200,internationalAdress);


            // 6 & 7. Add shipments to DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            //// 8. Print all shipments
            Console.WriteLine("\n--- All Shipments ---");
            center.PrintAllShipments(); 

            // 9.
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);
            //

            Shipment shipment = new Shipment("1023 - 2mfv");
            shipment.UpdateDeliveryFee(299.9m);
            shipment.UpdateTheWeight(100.29m);

            Shipment[] shipment1 =
            {
                international,
                standard,
                express,
            };
            for(int i = 0; i < shipment1.Length; i++)
            {
                Console.WriteLine(shipment1[i]);
            }
            //PriorityInternationalShipment priority = new PriorityInternationalShipment();
            // after initalize all ctor
            // if you tried to call
            // override the nethod you will not be able to callit and modified


            // but you cannot call that class who have a sealed 
            //CompletedShipment 
            // you can not


        }
    }
}
