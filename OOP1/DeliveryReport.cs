using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine($" tracking status is {shipment.GetTrackingStatus()}");
        }
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($" insurance cost is {shipment.CalculateInsurance()}");

        }

    }
}
