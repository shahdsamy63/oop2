namespace OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Assignment 2 oop



            #region Part 01 : Theoretical Questions

            /*Q1 a >> Abstraction is hiding implementaions details and showing only the necessary information to the user.
             *   b >> because it enhance security by hiding sensitive details ,makes code more maintainable and reusable and reduces complexity.*/

            //Q2 a >>abstract class can have both abstract and concrete methods ,fields, constructors ,use any access modifiers and class can inherit one abstract class.
            //       interface can have abstract and default implementation methods ,cant have fields(only cont) or constructors and members are public and class can implement multiple interfaces.
            //       interface mainly used as a contract while abstract class provide a common base for classes share common behavior.

            //   b >> when i need a contract for classes to folllow and if i dont care about constructors and to support multiple inheritance.
            //   c >> no , yes.

            #endregion




            #region Part 02 : Practical

          
            DeliveryCenter deliveryCenter = new();
            Console.WriteLine("Delivery Center");
            Console.WriteLine("=============================================");


            DeliveryAddress d = new("cairo", "street12", 5);
            StandardShipment standard = new("101","mobile",2,100,d);
            ExpressShipment express = new("102","laptop",4,200,d,100);
            InternationalShipment international = new("103","ipad",3,300,d,"US",200);
            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("=============================================");
            


            Console.WriteLine("Tracking Status");
            Console.WriteLine("=============================================");
            Console.WriteLine(standard.GetTrackingStatus());
            Console.WriteLine(express.GetTrackingStatus());
            Console.WriteLine(international.GetTrackingStatus());


            Console.WriteLine("=============================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("=============================================");
            Console.WriteLine($"Standard Shipment Insurance {standard.CalculateInsurance()} ");
            Console.WriteLine($"Express Shipment Insurance {express.CalculateInsurance()}");
            Console.WriteLine($"International Shipment Insurance {international.CalculateInsurance()}");
            Console.WriteLine("=============================================");



            ITrackable[] trackable= { standard, express, international };
            foreach(ITrackable item  in trackable)
            {
                Console.WriteLine(item.GetTrackingStatus());
            }


            Console.WriteLine("=============================================");
            IInsurable[] insurance = { standard, express, international };
            foreach (IInsurable item in insurance)
            {
                Console.WriteLine(item.CalculateInsurance());
            }



            #endregion



            #endregion















        }

    }
}
