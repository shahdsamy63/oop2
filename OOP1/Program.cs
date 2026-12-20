namespace OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Assignment 2 oop



            #region Part 01 : Theoretical Questions

            #region Q1 Object Copying

            //a >> the 2 objects will point to same address so any change in one will affect the other.
            //b >> no it doesnt create one assign ,it assign the refrence of the obj in memory not the actual values.
            //c >> copying object coping its values so any change in one will not affect the other,copying its refrence any change in one will affect the other.

            #endregion

            #region Q2 Shallow Copy vs Deep Copy

            //a >> create a new object and copies all value type field and addrees of refrence type fields.
            //b >> create a new object and copies all fields (value type and refrence type) values (independent copy for each obj).
            //c >> it will copy the refrence so any change in one will affect the other.
            //d >> it will create copletely different copy so any change in one will not affect the other.
            //e >> if we have different data for each object so if its deep copy changing in refrence fields values will not change the other.

            #endregion

            #region Q3 Static Members

            /*a >> static field can be accessed only using class name ,is shared by all objects and exists for the life time of the application.
                   instance field accessed using object refrence ,each obj has its own copy and exists as long as the object exists*/
            /*b >>  static method can be accessed only using class name ,is shared by all objects ,exists for the life time of the application cant be overriden.
                    no static method cant directly access instance members*/
            //c >>  static constructor is executed once during intializing the type and dont take params.
            /*d >>  class used to group related static members and all members must be static
                     no we cant create obj from static class.*/

            #endregion

            #region Q4 Extension Methods

            //a >> it lets u add new methods for an existing type without modifing the original type.
            //b >> this.
            //c >> in static class.
            //d >> no. 

            #endregion

            #region Q5 Partial Classes and Partial Methods

            //a >> class allows u to seprate defintion of a class into multiple files and all parts are combined by the combiler into single file.
            //b >> to enhance readability ,make code more cleaner and to make every class for specific role.
            //c >> method declared in partial class and implemented in another partial class and cant be public if we still didnt implemented it.
            //d >> it must be private or it will give compilation error.

            #endregion

            #endregion




            #region Part 02 : Practical





            //Console.WriteLine("Tracking Status");
            //Console.WriteLine("=============================================");
            //Console.WriteLine(standard.GetTrackingStatus());
            //Console.WriteLine(express.GetTrackingStatus());
            //Console.WriteLine(international.GetTrackingStatus());


            //Console.WriteLine("=============================================");
            //Console.WriteLine("Insurance");
            //Console.WriteLine("=============================================");
            //Console.WriteLine($"Standard Shipment Insurance {standard.CalculateInsurance()} ");
            //Console.WriteLine($"Express Shipment Insurance {express.CalculateInsurance()}");
            //Console.WriteLine($"International Shipment Insurance {international.CalculateInsurance()}");
            //Console.WriteLine("=============================================");



            //ITrackable[] trackable= { standard, express, international };
            //foreach(ITrackable item  in trackable)
            //{
            //    Console.WriteLine(item.GetTrackingStatus());
            //}


            //Console.WriteLine("=============================================");
            //IInsurable[] insurance = { standard, express, international };
            //foreach (IInsurable item in insurance)
            //{
            //    Console.WriteLine(item.CalculateInsurance());
            //}



            #endregion


            #region Part 02 : Practical

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            DeliveryCenter deliveryCenter = new();
            DeliveryAddress address1 = new("cairo", "street12", 5);

            StandardShipment standard = new("101", "mobile", 2, 100, address1);
            ExpressShipment express = new("102", "laptop", 4, 200, address1, 100);
            InternationalShipment international = new("103", "ipad", 3, 300, address1, "US", 200);

            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");


            #region Object Copying
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            StandardShipment shipment1 = new("109", "mobile", 20, 200, address1);
            StandardShipment shipment2 = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            shipment1.TrackingCode = "555";
            Console.WriteLine($"Original Shipment after changing : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment after changing : {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1,shipment2)}");
            #endregion


            #region Shallow Copy
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();

            shipment2 = (StandardShipment)shipment1.ShallowCopy();
            Console.WriteLine($"Shipment1 address before changing  : {shipment1.Destination.City}");
            Console.WriteLine($"Shipment2 address before changing  : {shipment2.Destination.City}");
            shipment2.Destination.City = "Giza";
            
            Console.WriteLine($"Shipment1 address after changing : {shipment1.Destination.City}");
            Console.WriteLine($"Shipment2 address after changing Shipment2 address : {shipment2.Destination.City}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shipment2.Destination)}");
            #endregion


            #region Deep Copy
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();

            shipment2 = (StandardShipment)shipment1.DeepCopy();
            Console.WriteLine($"Shipment1 address before changing  : {shipment1.Destination.City}");
            Console.WriteLine($"Shipment2 address before changing  : {shipment2.Destination.City}");
            shipment2.Destination.City = "Alex";
            Console.WriteLine($"Shipment1 address after changing : {shipment1.Destination.City}");
            Console.WriteLine($"Shipment2 address after changing Shipment2 address : {shipment2.Destination.City}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
            Console.WriteLine($"DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shipment2.Destination)}");
            #endregion


            #region Static Method
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();
            #endregion


            #region Extension Methods
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine($"{standard.TrackingCode} Is Delivered {standard.IsDelivered()}");
            Console.WriteLine($"{express.TrackingCode} Is Delivered {express.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered {international.IsDelivered()}");
            #endregion




            #region Partial 
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial");
            DeliveryUtilities.PrintSeparator();
            standard.UpdateTrackingStatus("has been Delivered");
            Console.WriteLine($"{standard.TrackingCode} Is Delivered {standard.IsDelivered()}");



            #endregion






            #endregion
            #endregion















        }

    }
}
