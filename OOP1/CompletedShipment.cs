using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal sealed class CompletedShipment:Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination) : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost { get; set; }

        public override void PrintShipment()
        {
           
        }
    }
}
