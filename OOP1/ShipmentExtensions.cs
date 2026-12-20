using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"TrackingCode : {shipment.TrackingCode},{shipment.GetType().Name},{shipment.Weight} KG ,{shipment.TrackingStatus}";
        }
        public static bool IsDelivered(this Shipment shipment)
        { 
            return (shipment.TrackingStatus== "has been Delivered"?true:false) ;
        }
        

    }
}
