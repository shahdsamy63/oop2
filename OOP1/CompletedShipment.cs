using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace OOP1
{
    internal sealed class CompletedShipment:Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination) : base(trackingCode, description, weight, deliveryFee, destination) { }
        private string status = "has been Delivered";

        public override decimal EstimatedCost { get; set; }
        public override string TrackingStatus
        {
            get { return status; }
            set { status = value; }
        }
        public override void PrintShipment()
        {
           
        }
        public override Shipment CopyShipment()
        {
            return new CompletedShipment(TrackingCode, Description, Weight, DeliveryFee, Destination);
        }
        public override object Clone()
        {
            return new CompletedShipment
            (
                 TrackingCode,
                 Description,
                 Weight,
                 DeliveryFee,
                 Destination.DeepCopy()
            );
        }
    }
}
